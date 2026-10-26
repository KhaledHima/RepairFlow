using System;
using System.Collections.Generic;
using System.Text;

namespace RepairFlow.Domain.Exceptions
{
    public class DomainRuleException : Exception
    {
        // Thrown when a domain invariant or lifecycle rule is violated

        public DomainRuleException(string message) : base(message) { }
    }
}
