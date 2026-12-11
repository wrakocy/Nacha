using Wrak.Nacha.Records;

namespace Wrak.Nacha.Building;

/// <summary>Collects the values of one entry for <see cref="BatchBuilder"/>. Get one from <see cref="BatchBuilder.AddEntry"/>.</summary>
public sealed class EntryBuilder
{
    private readonly int _transactionCode;
    private readonly string _receivingDfiIdentification;
    private readonly char _checkDigit;
    private readonly string _dfiAccountNumber;
    private readonly decimal _amount;
    private readonly string _receiverName;
    private readonly string _identificationNumber;
    private readonly List<string> _addenda = new();
    private string _discretionaryData = string.Empty;

    internal EntryBuilder(int transactionCode, string routingNumber, string dfiAccountNumber, decimal amount, string receiverName, string identificationNumber)
    {
        if (routingNumber == null)
        {
            throw new ArgumentNullException(nameof(routingNumber));
        }

        if (routingNumber.Length != 9)
        {
            throw new ArgumentException("The routing number must be 9 characters long.", nameof(routingNumber));
        }

        _transactionCode = transactionCode;
        _receivingDfiIdentification = routingNumber.Substring(0, 8);
        _checkDigit = routingNumber[8];
        _dfiAccountNumber = dfiAccountNumber ?? throw new ArgumentNullException(nameof(dfiAccountNumber));
        _amount = amount;
        _receiverName = receiverName ?? throw new ArgumentNullException(nameof(receiverName));
        _identificationNumber = identificationNumber ?? throw new ArgumentNullException(nameof(identificationNumber));
    }

    internal int Code => _transactionCode;

    /// <summary>Sets the entry's discretionary data (the payment type code for WEB and TEL). The default is blank.</summary>
    /// <param name="data">The discretionary data.</param>
    /// <returns>This builder.</returns>
    public EntryBuilder WithDiscretionaryData(string data)
    {
        _discretionaryData = data ?? throw new ArgumentNullException(nameof(data));
        return this;
    }

    /// <summary>Adds a payment-related addenda record (type 05). Its sequence numbers and the entry's addenda indicator are set for you.</summary>
    /// <param name="paymentRelatedInformation">The payment information.</param>
    /// <returns>This builder.</returns>
    public EntryBuilder AddPaymentAddenda(string paymentRelatedInformation)
    {
        _addenda.Add(paymentRelatedInformation ?? throw new ArgumentNullException(nameof(paymentRelatedInformation)));
        return this;
    }

    internal Entry Build(string traceNumber, int sequence, bool isCtx)
    {
        var detail = new EntryDetailRecord(
            _transactionCode,
            _receivingDfiIdentification,
            _checkDigit,
            _dfiAccountNumber,
            _amount,
            _identificationNumber,
            _receiverName,
            _discretionaryData,
            _addenda.Count > 0,
            traceNumber,
            isCtx ? _addenda.Count : null);

        var addenda = new List<AddendaRecord>(_addenda.Count);
        for (var i = 0; i < _addenda.Count; i++)
        {
            addenda.Add(new PaymentAddendaRecord(_addenda[i], i + 1, sequence));
        }

        return new Entry(detail, addenda);
    }
}
