USE GlassesStoreDB;
GO

-- ============================================================
-- FIX 1: Mở rộng cột MaBaoHanh từ VARCHAR(20) → VARCHAR(30)
-- (Mã bảo hành hiện tại có thể dài tới 25 ký tự)
-- ============================================================

-- Bước 1: Xóa FK ràng buộc tham chiếu tới BAOHANH nếu có
-- (BAOHANH không bị bảng khác tham chiếu nên bỏ qua bước này)

-- Bước 2: Thay đổi kích thước cột
ALTER TABLE BAOHANH ALTER COLUMN MaBaoHanh VARCHAR(30) NOT NULL;
GO

PRINT N'✅ Đã mở rộng MaBaoHanh → VARCHAR(30)';
GO


-- ============================================================
-- FIX 2: Cập nhật Stored Procedure sp_ThanhToanHoaDon
-- Sửa lỗi: Mã bảo hành tạo ra không vượt quá 30 ký tự
-- ============================================================

IF OBJECT_ID('sp_ThanhToanHoaDon') IS NOT NULL
    DROP PROCEDURE sp_ThanhToanHoaDon;
GO

CREATE PROCEDURE sp_ThanhToanHoaDon
    @MaTT       VARCHAR(20),
    @MaHoaDon   VARCHAR(20),
    @HinhThucTT NVARCHAR(50),
    @SoTien     DECIMAL(18, 2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ---- Kiểm tra hóa đơn có tồn tại không ----
    DECLARE @ActualSoTien DECIMAL(18, 2);
    SELECT @ActualSoTien = TongTien FROM HOADON WHERE MaHoaDon = @MaHoaDon;

    IF @ActualSoTien IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy hóa đơn cần thanh toán.', 16, 1);
        RETURN;
    END

    -- ---- Kiểm tra hóa đơn đã thanh toán chưa ----
    DECLARE @TrangThaiHD NVARCHAR(50);
    SELECT @TrangThaiHD = TrangThaiThanhToan FROM HOADON WHERE MaHoaDon = @MaHoaDon;

    IF @TrangThaiHD = N'Đã thanh toán'
    BEGIN
        RAISERROR(N'Hóa đơn này đã được thanh toán trước đó. Không thể thanh toán lại.', 16, 1);
        RETURN;
    END

    -- ---- Kiểm tra hóa đơn có ít nhất 1 sản phẩm không ----
    DECLARE @SoSanPham INT;
    SELECT @SoSanPham = COUNT(*) FROM CHITIETHOADON 
    WHERE MaHoaDon = @MaHoaDon AND TrangThai = N'Hoạt động';

    IF @SoSanPham = 0
    BEGIN
        RAISERROR(N'Hóa đơn chưa có sản phẩm nào. Vui lòng thêm sản phẩm trước khi thanh toán.', 16, 1);
        RETURN;
    END

    -- ---- Kiểm tra mã giao dịch có trùng không ----
    IF EXISTS (SELECT 1 FROM THANHTOAN WHERE MaTT = @MaTT)
    BEGIN
        RAISERROR(N'Mã giao dịch thanh toán đã tồn tại. Vui lòng thử lại.', 16, 1);
        RETURN;
    END

    -- ---- Thực hiện giao dịch ----
    BEGIN TRANSACTION;
    BEGIN TRY

        -- 1. Ghi nhận thanh toán
        INSERT INTO THANHTOAN (MaTT, MaHoaDon, NgayTT, HinhThucTT, SoTien, TrangThai)
        VALUES (@MaTT, @MaHoaDon, GETDATE(), @HinhThucTT, @ActualSoTien, N'Thành công');

        -- 2. Cập nhật trạng thái hóa đơn → Đã thanh toán
        --    (Trigger trg_TichDiemKhachHang sẽ tự động tích điểm sau bước này)
        UPDATE HOADON
        SET TrangThaiThanhToan = N'Đã thanh toán'
        WHERE MaHoaDon = @MaHoaDon;

        -- 3. Tạo phiếu bảo hành 1 năm cho từng sản phẩm trong hóa đơn (dùng CURSOR)
        DECLARE @MaKinh   VARCHAR(20);
        DECLARE @Counter  INT = 1;

        -- Tạo chuỗi timestamp 8 ký tự duy nhất trong giây
        DECLARE @TS VARCHAR(8) = FORMAT(GETDATE(), 'HHmmssff');

        DECLARE cur_BaoHanh CURSOR FOR
            SELECT MaKinh
            FROM   CHITIETHOADON
            WHERE  MaHoaDon = @MaHoaDon AND TrangThai = N'Hoạt động';

        OPEN cur_BaoHanh;
        FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Công thức: BH + 6 ký tự cuối MaHoaDon + 8 ký tự timestamp + số thứ tự (≤3 ký tự)
            -- = 2 + 6 + 8 + tối đa 3 = 19 ký tự → an toàn trong VARCHAR(30)
            DECLARE @MaBH VARCHAR(30) =
                'BH' + RIGHT(@MaHoaDon, 6) + @TS + CAST(@Counter AS VARCHAR(3));

            -- Phòng ngừa cực kỳ hiếm: nếu vẫn trùng thì thêm hậu tố ngẫu nhiên
            WHILE EXISTS (SELECT 1 FROM BAOHANH WHERE MaBaoHanh = @MaBH)
            BEGIN
                SET @MaBH = LEFT('BH' + RIGHT(@MaHoaDon, 6) + @TS + CAST(@Counter AS VARCHAR(3)), 25)
                            + CAST(ABS(CHECKSUM(NEWID())) % 99 + 1 AS VARCHAR(3));
            END

            INSERT INTO BAOHANH
                (MaBaoHanh, MaHoaDon, MaKinh, NgayBatDau, NgayKetThuc, TrangThaiBH, TrangThai)
            VALUES
                (@MaBH, @MaHoaDon, @MaKinh,
                 CAST(GETDATE() AS DATE),
                 DATEADD(year, 1, CAST(GETDATE() AS DATE)),
                 N'Còn hạn', N'Hoạt động');

            SET @Counter += 1;
            FETCH NEXT FROM cur_BaoHanh INTO @MaKinh;
        END

        CLOSE cur_BaoHanh;
        DEALLOCATE cur_BaoHanh;

        COMMIT TRANSACTION;
        PRINT N'✅ Thanh toán hóa đơn ' + @MaHoaDon + N' hoàn tất. Mã TT: ' + @MaTT;

    END TRY
    BEGIN CATCH
        -- Dọn dẹp cursor nếu còn mở
        IF CURSOR_STATUS('global', 'cur_BaoHanh') >= 0
        BEGIN
            CLOSE cur_BaoHanh;
            DEALLOCATE cur_BaoHanh;
        END

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrLine INT            = ERROR_LINE();
        DECLARE @ErrSev  INT            = ERROR_SEVERITY();

        -- Ném lại lỗi đầy đủ thông tin cho ứng dụng C#
        RAISERROR(N'sp_ThanhToanHoaDon - Line %d: %s', @ErrSev, 1, @ErrLine, @ErrMsg);
    END CATCH
END;
GO

PRINT N'✅ Đã cập nhật sp_ThanhToanHoaDon thành công!';
GO


-- ============================================================
-- FIX 3: Kiểm tra lại constraints để đảm bảo Unicode đúng
-- ============================================================

-- Xóa và tạo lại CHK_THANHTOAN_HinhThuc nếu cần
IF OBJECT_ID('CHK_THANHTOAN_HinhThuc') IS NOT NULL
    ALTER TABLE THANHTOAN DROP CONSTRAINT CHK_THANHTOAN_HinhThuc;
GO
ALTER TABLE THANHTOAN ADD CONSTRAINT CHK_THANHTOAN_HinhThuc
    CHECK (HinhThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ tín dụng'));
GO

IF OBJECT_ID('CHK_THANHTOAN_TrangThai') IS NOT NULL
    ALTER TABLE THANHTOAN DROP CONSTRAINT CHK_THANHTOAN_TrangThai;
GO
ALTER TABLE THANHTOAN ADD CONSTRAINT CHK_THANHTOAN_TrangThai
    CHECK (TrangThai IN (N'Thành công', N'Thất bại', N'Đang xử lý'));
GO

PRINT N'✅ Đã cập nhật CHECK constraints cho bảng THANHTOAN!';
GO

PRINT N'';
PRINT N'=== HOÀN TẤT TẤT CẢ CÁC FIX THANH TOÁN ===';
PRINT N'Bây giờ hãy chạy lại ứng dụng và thử thanh toán.';
GO
