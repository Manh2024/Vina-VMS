using System;

namespace AKC.VMS.CommonData
{
    /// <summary> [enum] Log View Message </summary>
    public enum LogViewLevel
    {
        //사용
        INFO,                       //일반적인 정보 저장(생산관련 LOT ID, PNL IN/OUT, 생산결과, 주요시나리오 등)
        USER_EVENT,            //사용자에 의한 이벤트 발생. 이벤트 로그 파일에도 별도로 저장한다.
        DEBUG,                    //디버깅 전용 로그. DEBUG로그에는 모든 로그타입을 저장한다.
        FATAL,                      //ERROR LOG에 남긴다.
        WARN,                      //ERROR LOG에 남긴다.

        TEST,                        //DeepCulus Test
        TRAINING                //DeepCulus Training
    }

    public class LogViewMsg
    {
        public DateTime time;
        public LogViewLevel logViewLevel;
        public string logdata;
    }
}
