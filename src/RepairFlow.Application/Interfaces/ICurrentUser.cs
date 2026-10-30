using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Application.Interfaces
{
    public interface ICurrentUser
    {
        int UserId { get; }
        bool IsInRole(string role);
    }
}
