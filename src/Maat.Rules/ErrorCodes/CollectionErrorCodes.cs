namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Coleções (<c>MAAT.COLLECTION.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CollectionErrorCodes
    {
        /// <summary><c>MAAT.COLLECTION.COUNT</c>: Quantidade de itens fora do intervalo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter entre {min} e {max} itens; tem {count}.</c></remarks>
        public const string Count = "MAAT.COLLECTION.COUNT";

        /// <summary><c>MAAT.COLLECTION.MIN_COUNT</c>: Menos itens que o mínimo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter pelo menos {min} itens; tem {count}.</c></remarks>
        public const string MinCount = "MAAT.COLLECTION.MIN_COUNT";

        /// <summary><c>MAAT.COLLECTION.MAX_COUNT</c>: Mais itens que o máximo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter no máximo {max} itens; tem {count}.</c></remarks>
        public const string MaxCount = "MAAT.COLLECTION.MAX_COUNT";

        /// <summary><c>MAAT.COLLECTION.NO_NULL_ITEMS</c>: Coleção com item nulo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter itens nulos.</c></remarks>
        public const string NoNullItems = "MAAT.COLLECTION.NO_NULL_ITEMS";

        /// <summary><c>MAAT.COLLECTION.UNIQUE</c>: Coleção com chave repetida.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter itens repetidos ({compare}).</c></remarks>
        public const string Unique = "MAAT.COLLECTION.UNIQUE";

        /// <summary><c>MAAT.COLLECTION.CONTAINS_ITEM</c>: Coleção sem o item.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter {compare}.</c></remarks>
        public const string ContainsItem = "MAAT.COLLECTION.CONTAINS_ITEM";

        /// <summary><c>MAAT.COLLECTION.NOT_CONTAINS_ITEM</c>: Coleção com o item proibido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode conter {compare}.</c></remarks>
        public const string NotContainsItem = "MAAT.COLLECTION.NOT_CONTAINS_ITEM";

        /// <summary><c>MAAT.COLLECTION.ALL</c>: Algum item não atende ao predicado.</summary>
        /// <remarks>Mensagem padrão: <c>Todos os itens de {field} devem atender à condição.</c></remarks>
        public const string All = "MAAT.COLLECTION.ALL";

        /// <summary><c>MAAT.COLLECTION.ANY</c>: Nenhum item atende ao predicado.</summary>
        /// <remarks>Mensagem padrão: <c>Pelo menos um item de {field} deve atender à condição.</c></remarks>
        public const string Any = "MAAT.COLLECTION.ANY";

        /// <summary><c>MAAT.COLLECTION.NONE</c>: Algum item atende ao predicado.</summary>
        /// <remarks>Mensagem padrão: <c>Nenhum item de {field} pode atender à condição.</c></remarks>
        public const string None = "MAAT.COLLECTION.NONE";

        /// <summary><c>MAAT.COLLECTION.ORDERED</c>: Itens fora de ordem.</summary>
        /// <remarks>Mensagem padrão: <c>Os itens de {field} devem estar em ordem {compare}.</c></remarks>
        public const string Ordered = "MAAT.COLLECTION.ORDERED";
    }
}
