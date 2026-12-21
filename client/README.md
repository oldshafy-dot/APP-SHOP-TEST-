# Mizze R14.54

Nguồn menu THiOS1.132.1. R14.54 đặt điều kiện Aim đầu/cổ ở đầu tab AIM; Khi bắn và Luôn luôn đều yêu cầu không có tường/bom keo che điểm ngắm. Bản này thêm chọn Cả hai/Tay trái/Tay phải cho nắm đấm, particle súng trên tay/lưng, native hit-resource binding và queue thông báo hạ gục theo phân tích file người dùng cung cấp. Aimkill native thử nghiệm nằm cuối tabAIM, mặc định tắt, dùng nhịp giới hạn và sát thương do vũ khí tính; không dùng rawpacket108. Xác thực online qua https://mizze.cheatiosvip.net. Bảng nhập key cố định giữa màn hình, không thể đóng, kéo hoặc ẩn trước khi đăng nhập thành công. Key được kiểm tra lại tự động; phiên tối đa 120 giây.

Build: node build.cjs ABS_TOOLCHAIN; node package.cjs; node verify-declarations.cjs ABS_TH_ASSEMBLY_DUMP; test.cjs kiểm tra xác thực online bằng VM và phản hồi giả lập; không chứa key mở khóa cục bộ. Hiện có6fix native; phải dùng cùng RuntimeTest/CompilerHost theo bản. Đóng lại UnityFS và ký nguyên bộ runtime sau build. Luôn tạo backup và xác minh checksum trước sửa/ghi đè.

Các báo cáo VM/bundle/proxy/native nằm trong gói. Chưa xác nhận đầy đủ hiệu ứng/âm thanh/hai tay trên iPhone hoặc sát thương server. Xem00_DOC_TRUOC.txt và NATIVE-EVIDENCE.md để biết phạm vi, cách dùng và giới hạn.
