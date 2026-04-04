namespace DeliveryConnected.Domain.ValueObjects;

// ─────────────────────────────────────────────────────────────────────────────
// O QUE É UM VALUE OBJECT?
//
// É um objeto definido pelo seu VALOR, não pela sua identidade.
// Dois Address com os mesmos dados são iguais — diferente de entidades
// como Order, onde dois pedidos com os mesmos dados são objetos distintos.
//
// Características:
//   - Imutável: uma vez criado, não muda. Se precisar alterar, cria novo.
//   - Sem ID próprio: não tem chave primária, vive dentro de uma entidade.
//   - Igualdade por valor: Address("Rua A") == Address("Rua A")
//
// No EF Core, Value Objects são mapeados como "Owned Types" (OwnsOne),
// ou seja, as colunas ficam na tabela da entidade dona.
//
// Exemplo — na tabela orders:
//   pickup_street | pickup_number | pickup_city | delivery_street | ...
// ─────────────────────────────────────────────────────────────────────────────
public sealed class Address
{
    public string Street { get; }
    public string Number { get; }
    public string Complement { get; }
    public string Neighborhood { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }

    // Construtor privado — só se cria via factory method Create()
    private Address(
        string street,
        string number,
        string complement,
        string neighborhood,
        string city,
        string state,
        string zipCode)
    {
        Street = street;
        Number = number;
        Complement = complement;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode;
    }

    // Construtor sem parâmetros exigido pelo EF Core para reconstruir o objeto
    private Address() { }

    /// <summary>
    /// Factory method: valida e cria o Address.
    /// Lança DomainException se algum campo obrigatório estiver vazio.
    /// </summary>
    public static Address Create(
        string street,
        string number,
        string complement,
        string neighborhood,
        string city,
        string state,
        string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new Exceptions.DomainException("Rua é obrigatória.");

        if (string.IsNullOrWhiteSpace(number))
            throw new Exceptions.DomainException("Número é obrigatório.");

        if (string.IsNullOrWhiteSpace(city))
            throw new Exceptions.DomainException("Cidade é obrigatória.");

        if (string.IsNullOrWhiteSpace(state) || state.Length != 2)
            throw new Exceptions.DomainException("Estado deve ter 2 caracteres (ex: SP).");

        // Remove traços e espaços do CEP antes de validar
        var cleanZip = zipCode?.Replace("-", "").Replace(" ", "") ?? "";
        if (cleanZip.Length != 8 || !cleanZip.All(char.IsDigit))
            throw new Exceptions.DomainException("CEP inválido. Use o formato 00000-000.");

        return new Address(
            street.Trim(),
            number.Trim(),
            complement?.Trim() ?? "",
            neighborhood.Trim(),
            city.Trim(),
            state.Trim().ToUpper(),
            cleanZip
        );
    }

    /// <summary>
    /// Retorna o endereço formatado como string única.
    /// Útil para exibição e para enviar ao frontend.
    /// </summary>
    public string ToFormattedString()
    {
        var parts = new List<string> { $"{Street}, {Number}" };

        if (!string.IsNullOrWhiteSpace(Complement))
            parts.Add(Complement);

        parts.Add(Neighborhood);
        parts.Add($"{City} - {State}");
        parts.Add($"CEP: {ZipCode[..5]}-{ZipCode[5..]}");

        return string.Join(", ", parts);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // IGUALDADE POR VALOR
    // Dois Address com os mesmos dados devem ser considerados iguais.
    // ─────────────────────────────────────────────────────────────────────────
    public override bool Equals(object? obj)
    {
        if (obj is not Address other) return false;

        return Street == other.Street
            && Number == other.Number
            && Complement == other.Complement
            && City == other.City
            && State == other.State
            && ZipCode == other.ZipCode;
    }

    public override int GetHashCode() =>
        HashCode.Combine(Street, Number, Complement, City, State, ZipCode);

    public static bool operator ==(Address? a, Address? b) => Equals(a, b);
    public static bool operator !=(Address? a, Address? b) => !Equals(a, b);
}