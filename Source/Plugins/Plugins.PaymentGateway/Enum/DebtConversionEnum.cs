namespace Plugins.PaymentGateway.Enum
{
    public enum DebtConversionEnum
    {
        CHECK_ACCOUNT_INFO,
        CHANGE_ACCOUNT_STATUS,
        ISSUING_FASMO,
        DO_DISBURSEMENT,
        DO_DISBURSEMENT_TRANSFER,
        DO_DISBURSEMENT_COMPLETION,
        FASMO_DISBURSEMENT_CLEARING,
        CREDIT_ADJUSTMENT,
    }

    public enum DebtConversionTypeEnum
    {
        Conversion,
        ReError,
        Retry,
        Timeout,
    }

    public enum DebtConversionStatusEnum
    {
        WAITING_FOR_APPROVAL,
        APPROVED,
        REJECTED,
        DELETED,
    }

    public enum DebtConversionProcessStatusEnum
    {
        PASSED,
        INVALID,
        FAILED,
        CACHED,
        DONE,
    }

}
