using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

public class Parameter
{
    public string Name { get; set; }
    public object Value { get; set; }

    public Parameter(string Name, object Value)
    {
        this.Name = Name;
        this.Value = Value;
    }
}
