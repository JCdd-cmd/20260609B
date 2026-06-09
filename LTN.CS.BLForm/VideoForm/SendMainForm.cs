using System;

namespace VideoForm
{
    internal class SendMainForm
    {
        private Action<object> sendMsgCars;

        public SendMainForm(Action<object> sendMsgCars)
        {
            this.sendMsgCars = sendMsgCars;
        }
    }
}