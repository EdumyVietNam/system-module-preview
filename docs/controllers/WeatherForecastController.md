# WeatherForecastController — endpoint mẫu

**Route:** `/system-module/api/v2/WeatherForecast` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/WeatherForecastController.cs` và `WeatherForecast.cs`. Đây là controller mẫu của template, không mang nghiệp vụ Edumy. Global `AuthorizeFilter` yêu cầu JWT hợp lệ dù controller không có `[Authorize]` riêng.

`GET /system-module/api/v2/WeatherForecast` không nhận body/query. Trả 200 với `data` là mảng **5** bản ghi `{date: "YYYY-MM-DD", temperatureC: number, temperatureF: number, summary: string}`. Ngày là 5 ngày tiếp theo tính từ giờ local server; nhiệt độ Celsius và summary được tạo ngẫu nhiên mỗi request, `temperatureF` là giá trị tính từ Celsius. Object result đi qua response filter nên thường có envelope `{success:true,error:"",data:[...]}`. 401 khi thiếu JWT; ngoại lệ không được action tự bắt và rơi vào exception filter 500.

Frontend sản phẩm không nên dùng dữ liệu này làm thời tiết thực hoặc dữ liệu dashboard; endpoint chỉ phù hợp kiểm tra API mẫu trong môi trường phát triển.
