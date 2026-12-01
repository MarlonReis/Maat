using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using VeritasLib.Internal;

namespace VeritasLib.Fluent
{
    /// <summary>Nome e leitor compilado de um campo, guardados em cache por membro.</summary>
    /// <remarks>O cache só memoriza delegates imutáveis e é thread-safe; não há estado observável compartilhado.</remarks>
    internal sealed class FieldAccessor<T, TField>
    {
        private static readonly ConcurrentDictionary<MemberInfo, FieldAccessor<T, TField>> Cache =
            new ConcurrentDictionary<MemberInfo, FieldAccessor<T, TField>>();

        private FieldAccessor(string name, Func<T, TField> getter)
        {
            Name = name;
            Getter = getter;
        }

        internal string Name { get; }

        internal Func<T, TField> Getter { get; }

        internal static FieldAccessor<T, TField> From(Expression<Func<T, TField>> selector)
        {
            if (selector is null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            if (!(selector.Body is MemberExpression member) || member.Expression != selector.Parameters[0])
            {
                throw new ArgumentException(CoreMessages.InvalidFieldSelector, nameof(selector));
            }

            return Cache.GetOrAdd(member.Member, _ => new FieldAccessor<T, TField>(member.Member.Name, selector.Compile()));
        }
    }
}
