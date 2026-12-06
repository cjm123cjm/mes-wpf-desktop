namespace MES.DeskApp.Entities
{
    /// <summary>
    /// 统一返回结果
    /// </summary>
    public class ResponseDto<T>
    {
        /// <summary>
        /// 200-成功，404-地址不存在,600-请求参数错误,500-服务器错误
        /// </summary>
        public int Code { get; set; } = 200;
        public string? Message { get; set; } = null;
        public T Result { get; set; }
    }
}
