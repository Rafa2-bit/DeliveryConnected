namespace DeliveryConnected.Domain.ValueObjects;

// ─────────────────────────────────────────────────────────────────────────────
// POR QUE UM VALUE OBJECT PARA DINHEIRO?
//
// Se você guardar valor como decimal simples, nada impede:
//   var taxa = -50.00m;     // taxa negativa
//   var total = 0.001m;     // centavo fracionado
//   var diferença = receita - custo;  // sem contexto de moeda
//
// Money encapsula as regras:
//   - Sempre positivo ou zero
//   - Sempre com 2 casas decimais (arredondamento correto)
//   - Operações monetárias com semântica clara
// ─────────────────────────────────────────────────────────────────────────────
public sealed class Money
{
    public decimal Amount { get; }

    // Constante útil para representar "sem valor" sem usar null
    public static readonly Money Zero = new(0);

    private Money(decimal amount)
    {
        // Garante sempre 2 casas decimais com arredondamento bancário (MidpointRounding.ToEven)
        // Evita problemas de ponto flutuante em cálculos de taxa
        Amount = Math.Round(amount, 2, MidpointRounding.ToEven);
    }

    /// <summary>
    /// Cria um Money validado. Lança DomainException se o valor for negativo.
    /// </summary>
    public static Money Of(decimal amount)
    {
        if (amount < 0)
            throw new Exceptions.DomainException($"Valor monetário não pode ser negativo: {amount}");

        return new Money(amount);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // OPERAÇÕES — retornam sempre um novo Money (imutabilidade)
    // ─────────────────────────────────────────────────────────────────────────

    public Money Add(Money other) => Of(Amount + other.Amount);

    public Money Subtract(Money other)
    {
        var result = Amount - other.Amount;
        if (result < 0)
            throw new Exceptions.DomainException("Subtração resultaria em valor negativo.");
        return Of(result);
    }

    /// <summary>
    /// Aplica um percentual. Ex: taxa de 10% sobre R$ 50,00 → R$ 5,00
    /// </summary>
    public Money Percentage(decimal percent)
    {
        if (percent < 0 || percent > 100)
            throw new Exceptions.DomainException("Percentual deve estar entre 0 e 100.");
        return Of(Amount * (percent / 100));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // FORMATAÇÃO
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>Retorna "R$ 50,00" formatado para pt-BR.</summary>
    public string ToDisplay() =>
        Amount.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));

    public override string ToString() => ToDisplay();

    // ─────────────────────────────────────────────────────────────────────────
    // IGUALDADE POR VALOR
    // ─────────────────────────────────────────────────────────────────────────
    public override bool Equals(object? obj) =>
        obj is Money other && Amount == other.Amount;

    public override int GetHashCode() => Amount.GetHashCode();

    public static bool operator ==(Money? a, Money? b) => Equals(a, b);
    public static bool operator !=(Money? a, Money? b) => !Equals(a, b);
    public static bool operator >(Money a, Money b) => a.Amount > b.Amount;
    public static bool operator <(Money a, Money b) => a.Amount < b.Amount;
    public static bool operator >=(Money a, Money b) => a.Amount >= b.Amount;
    public static bool operator <=(Money a, Money b) => a.Amount <= b.Amount;
}