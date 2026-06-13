USE GlassesStoreDB;
GO

IF OBJECT_ID('sp_ThanhToanHoaDon') IS NOT NULL
BEGIN
    DROP PROCEDURE sp_ThanhToanHoaDon;
END
GO

CREATE PROCEDURE sp_ThanhToanHoaDon
    @MaTT VARCHAR(20),
    @MaHoaDon VARCHAR(20),
    @HinhThucTT NVARCHAR(50),
    @SoTien DECIMAL(18, 2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra hóa đơn có tồn tại không
    DECLARE @ActualSoTien DECIMAL(18, 2);
    SELECT @ActualSoTien = TongTien FROM HOADON WHERE MaHoaDon = @MaHoaDon;
    
    IF @ActualSoTien IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy hóa đơn cần thanh toán.', 16, 1);
        RETURN;
    END

    -- Kiểm tra hóa đơn đã được thanh toán chưa
    DECLARE @TrangThaiTT NVARCHAR(50);
    SELECT @TrangThaiTT = TrangThaiThanhToan FROM HOADON WHERE MaHoaDon = @MaHoaDon;
    IF @TrangThaiTT = N'Đã thanh toán'
    BEGIN
        RAISERROR(N'Hóa đơn này đã được thanh toán trước đó.', 16, 1);
        RETURN;
    END

    -- Kiểm tra mã giao dịch thanh toán có trùng không
    IF EXISTS (SELECT 1 FROM THANHTOAN WHERE MaTT = @MaTT)
    BEGIN
        RAISERROR(N'Mã giao dịch thanh toán đã tồn tại.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- Thêm bản ghi thanh toán
        INSERT INTO THANHTOAN (MaTT, MaHoaDon, NgayTT, HinhThucTT, SoTien, TrangThai)
        VALUES (@MaTT, @MaHoaDon, GETDATE(), @HinhThucTT, @ActualSoTien, N'Thành công');
        
        -- Cập nhật trạng thái hóa đơn
        UPDATE HOADON
        SET TrangThaiThanhToan = N'Đã thanh toán'
        WHERE MaHoaDon = @MaHoaDon;
        
        -- Tự động tạo phiếu bảo hành cho từng sản phẩm (sử dụng timestamp để tránh trùng mã)
        DECLARE @MaKinh VARCHAR(20);
        DECLARE @Counter INT = 1;
        -- Tạo chuỗi timestamp ngắn gọn và duy nhất dựa trên thời điểm hiện tại
        DECLARE @TimeStamp VARCHAR(10) = FORMAT(GETDATE(), 'HHmmssff');
        
        DECLARE cur_BaoHanh CURSOR FOR 
        SELECT MaKinh FROM CHITIETHOADON 
        WHERE MaHoaDon = @MaHoaDon AND TrangThai = N'Hoạt động';
        
        OPEN cur_BaoHanh;
        FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Mã bảo hành: BH + 6 ký tự cuối MaHoaDon + timestamp 8 ký tự + số thứ tự
            -- Đảm bảo KHÔNG bao giờ bị trùng kể cả trong cùng giây
            DECLARE @MaBH VARCHAR(30) = 'BH' + RIGHT(@MaHoaDon, 6) + @TimeStamp + CAST(@Counter AS VARCHAR(3));
            
            -- Nếu vẫn tồn tại mã bảo hành này (trường hợp cực hiếm), thêm hậu tố ngẫu nhiên
            WHILE EXISTS (SELECT 1 FROM BAOHANH WHERE MaBaoHanh = @MaBH)
            BEGIN
                SET @MaBH = @MaBH + CAST(ABS(CHECKSUM(NEWID())) % 100 AS VARCHAR(5));
            END
            
            INSERT INTO BAOHANH (MaBaoHanh, MaHoaDon, MaKinh, NgayBatDau, NgayKetThuc, TrangThaiBH, TrangThai)
            VALUES (
                @MaBH,
                @MaHoaDon,
                @MaKinh,
                CAST(GETDATE() AS DATE),
                DATEADD(year, 1, CAST(GETDATE() AS DATE)),
                N'Còn hạn',
                N'Hoạt động'
            );
            
            SET @Counter = @Counter + 1;
            FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;
        END
        
        CLOSE cur_BaoHanh;
        DEALLOCATE cur_BaoHanh;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF CURSOR_STATUS('global', 'cur_BaoHanh') >= 0
        BEGIN
            CLOSE cur_BaoHanh;
            DEALLOCATE cur_BaoHanh;
        END
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END;
GO
