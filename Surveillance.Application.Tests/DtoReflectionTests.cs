using System;
using System.Linq;
using System.Reflection;
using Xunit;
using System.Collections;
using System.Collections.Generic;
using Surveillance.Application.Features.Cases.Commands;

namespace Surveillance.Application.Tests
{
    public class DtoReflectionTests
    {
        [Fact]
        public void AllDtos_HaveReadableWritableProperties()
        {
            var asm = typeof(CreateCaseCommand).Assembly;

            var types = asm.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && (
                    t.Name.EndsWith("Dto", StringComparison.OrdinalIgnoreCase) ||
                    (t.Namespace != null && t.Namespace.EndsWith(".DTOs")) ||
                    (t.Namespace != null && t.Namespace.Contains("Models"))
                ))
                .ToList();

            Assert.NotEmpty(types);

            foreach (var t in types)
            {
                // skip types without parameterless ctor
                var ctor = t.GetConstructor(Type.EmptyTypes);
                if (ctor == null)
                    continue;

                var inst = Activator.CreateInstance(t)!;
                var props = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var p in props)
                {
                    if (!p.CanWrite || !p.CanRead)
                        continue;

                    var pt = p.PropertyType;

                    object? sample = null;

                    if (pt == typeof(string)) sample = "x";
                    else if (pt == typeof(int)) sample = 1;
                    else if (pt == typeof(long)) sample = 1L;
                    else if (pt == typeof(bool)) sample = true;
                    else if (pt == typeof(double)) sample = 1.0;
                    else if (pt == typeof(decimal)) sample = 1m;
                    else if (pt == typeof(DateTime)) sample = DateTime.UtcNow;
                    else if (pt == typeof(Guid)) sample = Guid.NewGuid();
                    else if (pt.IsEnum) sample = Enum.GetValues(pt).GetValue(0);
                    else if (pt.IsGenericType && pt.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        var elem = pt.GetGenericArguments()[0];
                        var listType = typeof(List<>).MakeGenericType(elem);
                        var list = Activator.CreateInstance(listType) as IList;
                        if (list != null)
                        {
                            object? val = null;
                            if (elem == typeof(string)) val = "x";
                            else if (elem.IsValueType) val = Activator.CreateInstance(elem);
                            else
                            {
                                var ce = elem.GetConstructor(Type.EmptyTypes);
                                if (ce != null) val = Activator.CreateInstance(elem);
                            }
                            if (val != null) list.Add(val);
                            sample = list;
                        }
                    }
                    else
                    {
                        // try create nested object if possible
                        if (!pt.IsAbstract && pt.GetConstructor(Type.EmptyTypes) != null)
                        {
                            sample = Activator.CreateInstance(pt);
                        }
                    }

                    if (sample != null)
                    {
                        p.SetValue(inst, sample);
                        var read = p.GetValue(inst);
                        Assert.NotNull(read);
                    }
                }
            }
        }
    }
}