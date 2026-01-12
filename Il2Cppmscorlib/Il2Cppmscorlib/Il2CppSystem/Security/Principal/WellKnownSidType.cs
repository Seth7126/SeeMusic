using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003ED RID: 1005
	[OriginalName("mscorlib.dll", "System.Security.Principal", "WellKnownSidType")]
	public enum WellKnownSidType
	{
		// Token: 0x04002ABF RID: 10943
		NullSid,
		// Token: 0x04002AC0 RID: 10944
		WorldSid,
		// Token: 0x04002AC1 RID: 10945
		LocalSid,
		// Token: 0x04002AC2 RID: 10946
		CreatorOwnerSid,
		// Token: 0x04002AC3 RID: 10947
		CreatorGroupSid,
		// Token: 0x04002AC4 RID: 10948
		CreatorOwnerServerSid,
		// Token: 0x04002AC5 RID: 10949
		CreatorGroupServerSid,
		// Token: 0x04002AC6 RID: 10950
		NTAuthoritySid,
		// Token: 0x04002AC7 RID: 10951
		DialupSid,
		// Token: 0x04002AC8 RID: 10952
		NetworkSid,
		// Token: 0x04002AC9 RID: 10953
		BatchSid,
		// Token: 0x04002ACA RID: 10954
		InteractiveSid,
		// Token: 0x04002ACB RID: 10955
		ServiceSid,
		// Token: 0x04002ACC RID: 10956
		AnonymousSid,
		// Token: 0x04002ACD RID: 10957
		ProxySid,
		// Token: 0x04002ACE RID: 10958
		EnterpriseControllersSid,
		// Token: 0x04002ACF RID: 10959
		SelfSid,
		// Token: 0x04002AD0 RID: 10960
		AuthenticatedUserSid,
		// Token: 0x04002AD1 RID: 10961
		RestrictedCodeSid,
		// Token: 0x04002AD2 RID: 10962
		TerminalServerSid,
		// Token: 0x04002AD3 RID: 10963
		RemoteLogonIdSid,
		// Token: 0x04002AD4 RID: 10964
		LogonIdsSid,
		// Token: 0x04002AD5 RID: 10965
		LocalSystemSid,
		// Token: 0x04002AD6 RID: 10966
		LocalServiceSid,
		// Token: 0x04002AD7 RID: 10967
		NetworkServiceSid,
		// Token: 0x04002AD8 RID: 10968
		BuiltinDomainSid,
		// Token: 0x04002AD9 RID: 10969
		BuiltinAdministratorsSid,
		// Token: 0x04002ADA RID: 10970
		BuiltinUsersSid,
		// Token: 0x04002ADB RID: 10971
		BuiltinGuestsSid,
		// Token: 0x04002ADC RID: 10972
		BuiltinPowerUsersSid,
		// Token: 0x04002ADD RID: 10973
		BuiltinAccountOperatorsSid,
		// Token: 0x04002ADE RID: 10974
		BuiltinSystemOperatorsSid,
		// Token: 0x04002ADF RID: 10975
		BuiltinPrintOperatorsSid,
		// Token: 0x04002AE0 RID: 10976
		BuiltinBackupOperatorsSid,
		// Token: 0x04002AE1 RID: 10977
		BuiltinReplicatorSid,
		// Token: 0x04002AE2 RID: 10978
		BuiltinPreWindows2000CompatibleAccessSid,
		// Token: 0x04002AE3 RID: 10979
		BuiltinRemoteDesktopUsersSid,
		// Token: 0x04002AE4 RID: 10980
		BuiltinNetworkConfigurationOperatorsSid,
		// Token: 0x04002AE5 RID: 10981
		AccountAdministratorSid,
		// Token: 0x04002AE6 RID: 10982
		AccountGuestSid,
		// Token: 0x04002AE7 RID: 10983
		AccountKrbtgtSid,
		// Token: 0x04002AE8 RID: 10984
		AccountDomainAdminsSid,
		// Token: 0x04002AE9 RID: 10985
		AccountDomainUsersSid,
		// Token: 0x04002AEA RID: 10986
		AccountDomainGuestsSid,
		// Token: 0x04002AEB RID: 10987
		AccountComputersSid,
		// Token: 0x04002AEC RID: 10988
		AccountControllersSid,
		// Token: 0x04002AED RID: 10989
		AccountCertAdminsSid,
		// Token: 0x04002AEE RID: 10990
		AccountSchemaAdminsSid,
		// Token: 0x04002AEF RID: 10991
		AccountEnterpriseAdminsSid,
		// Token: 0x04002AF0 RID: 10992
		AccountPolicyAdminsSid,
		// Token: 0x04002AF1 RID: 10993
		AccountRasAndIasServersSid,
		// Token: 0x04002AF2 RID: 10994
		NtlmAuthenticationSid,
		// Token: 0x04002AF3 RID: 10995
		DigestAuthenticationSid,
		// Token: 0x04002AF4 RID: 10996
		SChannelAuthenticationSid,
		// Token: 0x04002AF5 RID: 10997
		ThisOrganizationSid,
		// Token: 0x04002AF6 RID: 10998
		OtherOrganizationSid,
		// Token: 0x04002AF7 RID: 10999
		BuiltinIncomingForestTrustBuildersSid,
		// Token: 0x04002AF8 RID: 11000
		BuiltinPerformanceMonitoringUsersSid,
		// Token: 0x04002AF9 RID: 11001
		BuiltinPerformanceLoggingUsersSid,
		// Token: 0x04002AFA RID: 11002
		BuiltinAuthorizationAccessSid,
		// Token: 0x04002AFB RID: 11003
		WinBuiltinTerminalServerLicenseServersSid,
		// Token: 0x04002AFC RID: 11004
		MaxDefined = 60,
		// Token: 0x04002AFD RID: 11005
		WinBuiltinDCOMUsersSid,
		// Token: 0x04002AFE RID: 11006
		WinBuiltinIUsersSid,
		// Token: 0x04002AFF RID: 11007
		WinIUserSid,
		// Token: 0x04002B00 RID: 11008
		WinBuiltinCryptoOperatorsSid,
		// Token: 0x04002B01 RID: 11009
		WinUntrustedLabelSid,
		// Token: 0x04002B02 RID: 11010
		WinLowLabelSid,
		// Token: 0x04002B03 RID: 11011
		WinMediumLabelSid,
		// Token: 0x04002B04 RID: 11012
		WinHighLabelSid,
		// Token: 0x04002B05 RID: 11013
		WinSystemLabelSid,
		// Token: 0x04002B06 RID: 11014
		WinWriteRestrictedCodeSid,
		// Token: 0x04002B07 RID: 11015
		WinCreatorOwnerRightsSid,
		// Token: 0x04002B08 RID: 11016
		WinCacheablePrincipalsGroupSid,
		// Token: 0x04002B09 RID: 11017
		WinNonCacheablePrincipalsGroupSid,
		// Token: 0x04002B0A RID: 11018
		WinEnterpriseReadonlyControllersSid,
		// Token: 0x04002B0B RID: 11019
		WinAccountReadonlyControllersSid,
		// Token: 0x04002B0C RID: 11020
		WinBuiltinEventLogReadersGroup,
		// Token: 0x04002B0D RID: 11021
		WinNewEnterpriseReadonlyControllersSid,
		// Token: 0x04002B0E RID: 11022
		WinBuiltinCertSvcDComAccessGroup,
		// Token: 0x04002B0F RID: 11023
		WinMediumPlusLabelSid,
		// Token: 0x04002B10 RID: 11024
		WinLocalLogonSid,
		// Token: 0x04002B11 RID: 11025
		WinConsoleLogonSid,
		// Token: 0x04002B12 RID: 11026
		WinThisOrganizationCertificateSid,
		// Token: 0x04002B13 RID: 11027
		WinApplicationPackageAuthoritySid,
		// Token: 0x04002B14 RID: 11028
		WinBuiltinAnyPackageSid,
		// Token: 0x04002B15 RID: 11029
		WinCapabilityInternetClientSid,
		// Token: 0x04002B16 RID: 11030
		WinCapabilityInternetClientServerSid,
		// Token: 0x04002B17 RID: 11031
		WinCapabilityPrivateNetworkClientServerSid,
		// Token: 0x04002B18 RID: 11032
		WinCapabilityPicturesLibrarySid,
		// Token: 0x04002B19 RID: 11033
		WinCapabilityVideosLibrarySid,
		// Token: 0x04002B1A RID: 11034
		WinCapabilityMusicLibrarySid,
		// Token: 0x04002B1B RID: 11035
		WinCapabilityDocumentsLibrarySid,
		// Token: 0x04002B1C RID: 11036
		WinCapabilitySharedUserCertificatesSid,
		// Token: 0x04002B1D RID: 11037
		WinCapabilityEnterpriseAuthenticationSid,
		// Token: 0x04002B1E RID: 11038
		WinCapabilityRemovableStorageSid
	}
}
