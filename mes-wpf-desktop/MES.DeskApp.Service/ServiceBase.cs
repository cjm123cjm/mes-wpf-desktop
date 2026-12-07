using MES.DeskApp.Entities;
using MES.DeskApp.Utils;
using System;

namespace MES.DeskApp.Service
{
    public class ServiceBase
    {
        public T GetResult<T>(string json)
        {
            var result = JsonUtil.Deserializer<ResponseDto<T>>(json);

            if (result == null)
            {
                throw new Exception("数据获取失败");
            }

            if (result.Code != 200)
            {
                throw new Exception(result.Message);
            }

            return result.Result;
        }
    }
}
