using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvtoCars.Application.Interfaces
{
    public interface IEventPublisher
    {
        Task Publish<T>(T e);
    }
}
