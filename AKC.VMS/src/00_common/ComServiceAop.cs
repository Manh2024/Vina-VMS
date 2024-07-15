using AKC.VMS.CommonData;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.VMS.src.common
{
    class ComServiceAop<T> : RealProxy
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private object _decorated;
        public ComServiceAop(Type interfaceType, object decorated)
             : base(interfaceType)
        {
            _decorated = decorated;
        }

        public T Create()
        {
            object proxy = this.GetTransparentProxy();
            return (T)proxy;
        }

        public override IMessage Invoke(IMessage msg)
        {
            var methodCall = msg as IMethodCallMessage;
            var methodInfo = methodCall.MethodBase;
            try
            {
                string paramInfo = "";
                for (int i = 0; i < methodCall.ArgCount; i++)
                {
                    string paramVal = "";
                    try
                    {
                        paramVal = JsonConvert.SerializeObject(methodCall.GetArg(i));
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            paramVal = methodCall.GetArg(i) == null ? "null" : methodCall.GetArg(i).ToString();
                        }
                        catch
                        {

                        }
                    }

                    paramInfo += methodCall.GetArgName(i) + " : " + paramVal + " , ";
                }
                string userId = "";
                if (ComGlobal.loggedInUser != null)
                {
                    userId = ComGlobal.loggedInUser.UserID;
                }
                log.Info(@" | Start | Method_Name = " + methodInfo.Name + @" | Param = { " + (string.IsNullOrEmpty(paramInfo) ? "" : paramInfo.Substring(0, paramInfo.Length - 2)) + " } | User = " + userId);

                var result = methodInfo.Invoke(_decorated, methodCall.Args);

                string returnVal = JsonConvert.SerializeObject(result);
                if ("null".Equals(returnVal.ToLower()))
                {
                    log.Info(@" | End | Method_Name = " + methodInfo.Name + @" | Return_Type = { NULL }");
                }
                else
                {
                    returnVal = returnVal.Length > 2000 ?  returnVal.Substring(0, 1999) + "...." : returnVal;
                    log.Info(@" | End | Method_Name = " + methodInfo.Name + @" | Return_Type = {" + result.GetType() + "} | Return_Value = { " + returnVal + " }");
                }

                return new ReturnMessage(result, null, 0, methodCall.LogicalCallContext, methodCall);
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    log.Error(@" | Exception | Method_Name = " + methodInfo.Name + " | Message = " + ex.InnerException.Message + " | Stack_Trace = " + ex.InnerException.StackTrace);
                    MessageBox.Show("Message = " + ex.InnerException.Message + "\nStack_Trace = " + ex.InnerException.StackTrace);
                    throw ex;
                }
                else
                {
                    log.Error(@" | Exception | Method_Name = " + methodInfo.Name + " | Message = " + ex.Message + " | Stack_Trace = " + ex.StackTrace);
                    MessageBox.Show("Message = " + ex.Message + "\nStack_Trace = " + ex.StackTrace);
                    throw ex;
                }
            }
        }
    }
}
