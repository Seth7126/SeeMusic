using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x02000171 RID: 369
	[OriginalName("System.dll", "System.Net", "HttpStatusCode")]
	public enum HttpStatusCode
	{
		// Token: 0x04001140 RID: 4416
		Continue = 100,
		// Token: 0x04001141 RID: 4417
		SwitchingProtocols,
		// Token: 0x04001142 RID: 4418
		Processing,
		// Token: 0x04001143 RID: 4419
		EarlyHints,
		// Token: 0x04001144 RID: 4420
		OK = 200,
		// Token: 0x04001145 RID: 4421
		Created,
		// Token: 0x04001146 RID: 4422
		Accepted,
		// Token: 0x04001147 RID: 4423
		NonAuthoritativeInformation,
		// Token: 0x04001148 RID: 4424
		NoContent,
		// Token: 0x04001149 RID: 4425
		ResetContent,
		// Token: 0x0400114A RID: 4426
		PartialContent,
		// Token: 0x0400114B RID: 4427
		MultiStatus,
		// Token: 0x0400114C RID: 4428
		AlreadyReported,
		// Token: 0x0400114D RID: 4429
		IMUsed = 226,
		// Token: 0x0400114E RID: 4430
		MultipleChoices = 300,
		// Token: 0x0400114F RID: 4431
		Ambiguous = 300,
		// Token: 0x04001150 RID: 4432
		MovedPermanently,
		// Token: 0x04001151 RID: 4433
		Moved = 301,
		// Token: 0x04001152 RID: 4434
		Found,
		// Token: 0x04001153 RID: 4435
		Redirect = 302,
		// Token: 0x04001154 RID: 4436
		SeeOther,
		// Token: 0x04001155 RID: 4437
		RedirectMethod = 303,
		// Token: 0x04001156 RID: 4438
		NotModified,
		// Token: 0x04001157 RID: 4439
		UseProxy,
		// Token: 0x04001158 RID: 4440
		Unused,
		// Token: 0x04001159 RID: 4441
		TemporaryRedirect,
		// Token: 0x0400115A RID: 4442
		RedirectKeepVerb = 307,
		// Token: 0x0400115B RID: 4443
		PermanentRedirect,
		// Token: 0x0400115C RID: 4444
		BadRequest = 400,
		// Token: 0x0400115D RID: 4445
		Unauthorized,
		// Token: 0x0400115E RID: 4446
		PaymentRequired,
		// Token: 0x0400115F RID: 4447
		Forbidden,
		// Token: 0x04001160 RID: 4448
		NotFound,
		// Token: 0x04001161 RID: 4449
		MethodNotAllowed,
		// Token: 0x04001162 RID: 4450
		NotAcceptable,
		// Token: 0x04001163 RID: 4451
		ProxyAuthenticationRequired,
		// Token: 0x04001164 RID: 4452
		RequestTimeout,
		// Token: 0x04001165 RID: 4453
		Conflict,
		// Token: 0x04001166 RID: 4454
		Gone,
		// Token: 0x04001167 RID: 4455
		LengthRequired,
		// Token: 0x04001168 RID: 4456
		PreconditionFailed,
		// Token: 0x04001169 RID: 4457
		RequestEntityTooLarge,
		// Token: 0x0400116A RID: 4458
		RequestUriTooLong,
		// Token: 0x0400116B RID: 4459
		UnsupportedMediaType,
		// Token: 0x0400116C RID: 4460
		RequestedRangeNotSatisfiable,
		// Token: 0x0400116D RID: 4461
		ExpectationFailed,
		// Token: 0x0400116E RID: 4462
		MisdirectedRequest = 421,
		// Token: 0x0400116F RID: 4463
		UnprocessableEntity,
		// Token: 0x04001170 RID: 4464
		Locked,
		// Token: 0x04001171 RID: 4465
		FailedDependency,
		// Token: 0x04001172 RID: 4466
		UpgradeRequired = 426,
		// Token: 0x04001173 RID: 4467
		PreconditionRequired = 428,
		// Token: 0x04001174 RID: 4468
		TooManyRequests,
		// Token: 0x04001175 RID: 4469
		RequestHeaderFieldsTooLarge = 431,
		// Token: 0x04001176 RID: 4470
		UnavailableForLegalReasons = 451,
		// Token: 0x04001177 RID: 4471
		InternalServerError = 500,
		// Token: 0x04001178 RID: 4472
		NotImplemented,
		// Token: 0x04001179 RID: 4473
		BadGateway,
		// Token: 0x0400117A RID: 4474
		ServiceUnavailable,
		// Token: 0x0400117B RID: 4475
		GatewayTimeout,
		// Token: 0x0400117C RID: 4476
		HttpVersionNotSupported,
		// Token: 0x0400117D RID: 4477
		VariantAlsoNegotiates,
		// Token: 0x0400117E RID: 4478
		InsufficientStorage,
		// Token: 0x0400117F RID: 4479
		LoopDetected,
		// Token: 0x04001180 RID: 4480
		NotExtended = 510,
		// Token: 0x04001181 RID: 4481
		NetworkAuthenticationRequired
	}
}
