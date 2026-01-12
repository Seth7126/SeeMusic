using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000687 RID: 1671
	[Serializable]
	public sealed class NumberFormatInfo : Object
	{
		// Token: 0x06004FE0 RID: 20448 RVA: 0x001B0B98 File Offset: 0x001AED98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351865, XrefRangeEnd = 1351866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NumberFormatInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004FE1 RID: 20449 RVA: 0x001B0BE4 File Offset: 0x001AEDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351866, XrefRangeEnd = 1351871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSerializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004FE2 RID: 20450 RVA: 0x001B0C44 File Offset: 0x001AEE44
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004FE3 RID: 20451 RVA: 0x001B0CA4 File Offset: 0x001AEEA4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004FE4 RID: 20452 RVA: 0x001B0D04 File Offset: 0x001AEF04
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1351997, RefRangeEnd = 1352002, XrefRangeStart = 1351871, XrefRangeEnd = 1351997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NumberFormatInfo(CultureData cultureData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cultureData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004FE5 RID: 20453 RVA: 0x001B0D68 File Offset: 0x001AEF68
		[CallerCount(0)]
		public unsafe void VerifyWritable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_VerifyWritable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06004FE6 RID: 20454 RVA: 0x001B0DAC File Offset: 0x001AEFAC
		public unsafe static NumberFormatInfo InvariantInfo
		{
			[CallerCount(97)]
			[CachedScanResults(RefRangeStart = 1352017, RefRangeEnd = 1352114, XrefRangeStart = 1352002, XrefRangeEnd = 1352017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004FE7 RID: 20455 RVA: 0x001B0DF4 File Offset: 0x001AEFF4
		[CallerCount(58)]
		[CachedScanResults(RefRangeStart = 1352121, RefRangeEnd = 1352179, XrefRangeStart = 1352114, XrefRangeEnd = 1352121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NumberFormatInfo GetInstance(IFormatProvider formatProvider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_GetInstance_Public_Static_NumberFormatInfo_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004FE8 RID: 20456 RVA: 0x001B0E54 File Offset: 0x001AF054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352182, RefRangeEnd = 1352184, XrefRangeStart = 1352179, XrefRangeEnd = 1352182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06004FE9 RID: 20457 RVA: 0x001B0EAC File Offset: 0x001AF0AC
		public unsafe int CurrencyDecimalDigits
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyDecimalDigits_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06004FEA RID: 20458 RVA: 0x001B0EFC File Offset: 0x001AF0FC
		public unsafe string CurrencyDecimalSeparator
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyDecimalSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06004FEB RID: 20459 RVA: 0x001B0F48 File Offset: 0x001AF148
		public unsafe bool IsReadOnly
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06004FEC RID: 20460 RVA: 0x001B0F98 File Offset: 0x001AF198
		public unsafe Il2CppStructArray<int> CurrencyGroupSizes
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1352187, RefRangeEnd = 1352188, XrefRangeStart = 1352184, XrefRangeEnd = 1352187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyGroupSizes_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x06004FED RID: 20461 RVA: 0x001B0FF0 File Offset: 0x001AF1F0
		public unsafe Il2CppStructArray<int> NumberGroupSizes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1352191, RefRangeEnd = 1352194, XrefRangeStart = 1352188, XrefRangeEnd = 1352191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NumberGroupSizes_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x06004FEE RID: 20462 RVA: 0x001B1048 File Offset: 0x001AF248
		public unsafe Il2CppStructArray<int> PercentGroupSizes
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1352197, RefRangeEnd = 1352198, XrefRangeStart = 1352194, XrefRangeEnd = 1352197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentGroupSizes_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06004FEF RID: 20463 RVA: 0x001B10A0 File Offset: 0x001AF2A0
		public unsafe string CurrencyGroupSeparator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyGroupSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x06004FF0 RID: 20464 RVA: 0x001B10EC File Offset: 0x001AF2EC
		public unsafe string CurrencySymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencySymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x06004FF1 RID: 20465 RVA: 0x001B1138 File Offset: 0x001AF338
		public unsafe static NumberFormatInfo CurrentInfo
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 1352204, RefRangeEnd = 1352225, XrefRangeStart = 1352198, XrefRangeEnd = 1352204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x06004FF2 RID: 20466 RVA: 0x001B1180 File Offset: 0x001AF380
		// (set) Token: 0x06004FF3 RID: 20467 RVA: 0x001B11CC File Offset: 0x001AF3CC
		public unsafe string NaNSymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NaNSymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352225, XrefRangeEnd = 1352243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_set_NaNSymbol_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x06004FF4 RID: 20468 RVA: 0x001B1228 File Offset: 0x001AF428
		public unsafe int CurrencyNegativePattern
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyNegativePattern_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x06004FF5 RID: 20469 RVA: 0x001B1278 File Offset: 0x001AF478
		public unsafe int NumberNegativePattern
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NumberNegativePattern_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x06004FF6 RID: 20470 RVA: 0x001B12C8 File Offset: 0x001AF4C8
		public unsafe int PercentPositivePattern
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentPositivePattern_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06004FF7 RID: 20471 RVA: 0x001B1318 File Offset: 0x001AF518
		public unsafe int PercentNegativePattern
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentNegativePattern_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x06004FF8 RID: 20472 RVA: 0x001B1368 File Offset: 0x001AF568
		public unsafe string NegativeInfinitySymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NegativeInfinitySymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x06004FF9 RID: 20473 RVA: 0x001B13B4 File Offset: 0x001AF5B4
		public unsafe string NegativeSign
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NegativeSign_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x06004FFA RID: 20474 RVA: 0x001B1400 File Offset: 0x001AF600
		public unsafe int NumberDecimalDigits
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NumberDecimalDigits_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x06004FFB RID: 20475 RVA: 0x001B1450 File Offset: 0x001AF650
		public unsafe string NumberDecimalSeparator
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NumberDecimalSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06004FFC RID: 20476 RVA: 0x001B149C File Offset: 0x001AF69C
		public unsafe string NumberGroupSeparator
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_NumberGroupSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06004FFD RID: 20477 RVA: 0x001B14E8 File Offset: 0x001AF6E8
		public unsafe int CurrencyPositivePattern
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyPositivePattern_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x06004FFE RID: 20478 RVA: 0x001B1538 File Offset: 0x001AF738
		public unsafe string PositiveInfinitySymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PositiveInfinitySymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x06004FFF RID: 20479 RVA: 0x001B1584 File Offset: 0x001AF784
		public unsafe string PositiveSign
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PositiveSign_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x001B15D0 File Offset: 0x001AF7D0
		public unsafe int PercentDecimalDigits
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentDecimalDigits_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x06005001 RID: 20481 RVA: 0x001B1620 File Offset: 0x001AF820
		public unsafe string PercentDecimalSeparator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentDecimalSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x001B166C File Offset: 0x001AF86C
		public unsafe string PercentGroupSeparator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentGroupSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06005003 RID: 20483 RVA: 0x001B16B8 File Offset: 0x001AF8B8
		public unsafe string PercentSymbol
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PercentSymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x001B1704 File Offset: 0x001AF904
		public unsafe string PerMilleSymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_get_PerMilleSymbol_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005005 RID: 20485 RVA: 0x001B1750 File Offset: 0x001AF950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352243, XrefRangeEnd = 1352250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetFormat(Type formatType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06005006 RID: 20486 RVA: 0x001B17C0 File Offset: 0x001AF9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352250, XrefRangeEnd = 1352253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NumberFormatInfo ReadOnly(NumberFormatInfo nfi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nfi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_ReadOnly_Public_Static_NumberFormatInfo_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06005007 RID: 20487 RVA: 0x001B1820 File Offset: 0x001AFA20
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 1352253, RefRangeEnd = 1352275, XrefRangeStart = 1352253, XrefRangeEnd = 1352253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateParseStyleInteger(NumberStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_ValidateParseStyleInteger_Internal_Static_Void_NumberStyles_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005008 RID: 20488 RVA: 0x001B1868 File Offset: 0x001AFA68
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1352275, RefRangeEnd = 1352281, XrefRangeStart = 1352275, XrefRangeEnd = 1352275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateParseStyleFloatingPoint(NumberStyles style)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumberFormatInfo.NativeMethodInfoPtr_ValidateParseStyleFloatingPoint_Internal_Static_Void_NumberStyles_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x001B18B0 File Offset: 0x001AFAB0
		// Note: this type is marked as 'beforefieldinit'.
		static NumberFormatInfo()
		{
			Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "NumberFormatInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr);
			NumberFormatInfo.NativeFieldInfoPtr_invariantInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "invariantInfo");
			NumberFormatInfo.NativeFieldInfoPtr_numberGroupSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "numberGroupSizes");
			NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyGroupSizes");
			NumberFormatInfo.NativeFieldInfoPtr_percentGroupSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentGroupSizes");
			NumberFormatInfo.NativeFieldInfoPtr_positiveSign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "positiveSign");
			NumberFormatInfo.NativeFieldInfoPtr_negativeSign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "negativeSign");
			NumberFormatInfo.NativeFieldInfoPtr_numberDecimalSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "numberDecimalSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_numberGroupSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "numberGroupSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyGroupSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyDecimalSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_currencySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencySymbol");
			NumberFormatInfo.NativeFieldInfoPtr_ansiCurrencySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "ansiCurrencySymbol");
			NumberFormatInfo.NativeFieldInfoPtr_nanSymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "nanSymbol");
			NumberFormatInfo.NativeFieldInfoPtr_positiveInfinitySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "positiveInfinitySymbol");
			NumberFormatInfo.NativeFieldInfoPtr_negativeInfinitySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "negativeInfinitySymbol");
			NumberFormatInfo.NativeFieldInfoPtr_percentDecimalSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentDecimalSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_percentGroupSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentGroupSeparator");
			NumberFormatInfo.NativeFieldInfoPtr_percentSymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentSymbol");
			NumberFormatInfo.NativeFieldInfoPtr_perMilleSymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "perMilleSymbol");
			NumberFormatInfo.NativeFieldInfoPtr_nativeDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "nativeDigits");
			NumberFormatInfo.NativeFieldInfoPtr_m_dataItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "m_dataItem");
			NumberFormatInfo.NativeFieldInfoPtr_numberDecimalDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "numberDecimalDigits");
			NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyDecimalDigits");
			NumberFormatInfo.NativeFieldInfoPtr_currencyPositivePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyPositivePattern");
			NumberFormatInfo.NativeFieldInfoPtr_currencyNegativePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "currencyNegativePattern");
			NumberFormatInfo.NativeFieldInfoPtr_numberNegativePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "numberNegativePattern");
			NumberFormatInfo.NativeFieldInfoPtr_percentPositivePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentPositivePattern");
			NumberFormatInfo.NativeFieldInfoPtr_percentNegativePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentNegativePattern");
			NumberFormatInfo.NativeFieldInfoPtr_percentDecimalDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "percentDecimalDigits");
			NumberFormatInfo.NativeFieldInfoPtr_digitSubstitution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "digitSubstitution");
			NumberFormatInfo.NativeFieldInfoPtr_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "isReadOnly");
			NumberFormatInfo.NativeFieldInfoPtr_m_useUserOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "m_useUserOverride");
			NumberFormatInfo.NativeFieldInfoPtr_m_isInvariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "m_isInvariant");
			NumberFormatInfo.NativeFieldInfoPtr_validForParseAsNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "validForParseAsNumber");
			NumberFormatInfo.NativeFieldInfoPtr_validForParseAsCurrency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "validForParseAsCurrency");
			NumberFormatInfo.NativeFieldInfoPtr_InvalidNumberStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, "InvalidNumberStyles");
			NumberFormatInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673973);
			NumberFormatInfo.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673974);
			NumberFormatInfo.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673975);
			NumberFormatInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673976);
			NumberFormatInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673977);
			NumberFormatInfo.NativeMethodInfoPtr_VerifyWritable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673978);
			NumberFormatInfo.NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673979);
			NumberFormatInfo.NativeMethodInfoPtr_GetInstance_Public_Static_NumberFormatInfo_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673980);
			NumberFormatInfo.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673981);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyDecimalDigits_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673982);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyDecimalSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673983);
			NumberFormatInfo.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673984);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyGroupSizes_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673985);
			NumberFormatInfo.NativeMethodInfoPtr_get_NumberGroupSizes_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673986);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentGroupSizes_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673987);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyGroupSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673988);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencySymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673989);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673990);
			NumberFormatInfo.NativeMethodInfoPtr_get_NaNSymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673991);
			NumberFormatInfo.NativeMethodInfoPtr_set_NaNSymbol_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673992);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyNegativePattern_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673993);
			NumberFormatInfo.NativeMethodInfoPtr_get_NumberNegativePattern_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673994);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentPositivePattern_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673995);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentNegativePattern_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673996);
			NumberFormatInfo.NativeMethodInfoPtr_get_NegativeInfinitySymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673997);
			NumberFormatInfo.NativeMethodInfoPtr_get_NegativeSign_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673998);
			NumberFormatInfo.NativeMethodInfoPtr_get_NumberDecimalDigits_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100673999);
			NumberFormatInfo.NativeMethodInfoPtr_get_NumberDecimalSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674000);
			NumberFormatInfo.NativeMethodInfoPtr_get_NumberGroupSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674001);
			NumberFormatInfo.NativeMethodInfoPtr_get_CurrencyPositivePattern_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674002);
			NumberFormatInfo.NativeMethodInfoPtr_get_PositiveInfinitySymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674003);
			NumberFormatInfo.NativeMethodInfoPtr_get_PositiveSign_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674004);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentDecimalDigits_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674005);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentDecimalSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674006);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentGroupSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674007);
			NumberFormatInfo.NativeMethodInfoPtr_get_PercentSymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674008);
			NumberFormatInfo.NativeMethodInfoPtr_get_PerMilleSymbol_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674009);
			NumberFormatInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674010);
			NumberFormatInfo.NativeMethodInfoPtr_ReadOnly_Public_Static_NumberFormatInfo_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674011);
			NumberFormatInfo.NativeMethodInfoPtr_ValidateParseStyleInteger_Internal_Static_Void_NumberStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674012);
			NumberFormatInfo.NativeMethodInfoPtr_ValidateParseStyleFloatingPoint_Internal_Static_Void_NumberStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumberFormatInfo>.NativeClassPtr, 100674013);
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x0000215C File Offset: 0x0000035C
		public NumberFormatInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x0600500B RID: 20491 RVA: 0x001B1EE4 File Offset: 0x001B00E4
		// (set) Token: 0x0600500C RID: 20492 RVA: 0x001B1F0F File Offset: 0x001B010F
		public unsafe static NumberFormatInfo invariantInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NumberFormatInfo.NativeFieldInfoPtr_invariantInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NumberFormatInfo.NativeFieldInfoPtr_invariantInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x0600500D RID: 20493 RVA: 0x001B1F24 File Offset: 0x001B0124
		// (set) Token: 0x0600500E RID: 20494 RVA: 0x001B1F58 File Offset: 0x001B0158
		public unsafe Il2CppStructArray<int> numberGroupSizes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberGroupSizes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberGroupSizes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x0600500F RID: 20495 RVA: 0x001B1F80 File Offset: 0x001B0180
		// (set) Token: 0x06005010 RID: 20496 RVA: 0x001B1FB4 File Offset: 0x001B01B4
		public unsafe Il2CppStructArray<int> currencyGroupSizes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSizes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSizes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x06005011 RID: 20497 RVA: 0x001B1FDC File Offset: 0x001B01DC
		// (set) Token: 0x06005012 RID: 20498 RVA: 0x001B2010 File Offset: 0x001B0210
		public unsafe Il2CppStructArray<int> percentGroupSizes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentGroupSizes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentGroupSizes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x06005013 RID: 20499 RVA: 0x001B2038 File Offset: 0x001B0238
		// (set) Token: 0x06005014 RID: 20500 RVA: 0x001B2061 File Offset: 0x001B0261
		public unsafe string positiveSign
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_positiveSign);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_positiveSign), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x06005015 RID: 20501 RVA: 0x001B2088 File Offset: 0x001B0288
		// (set) Token: 0x06005016 RID: 20502 RVA: 0x001B20B1 File Offset: 0x001B02B1
		public unsafe string negativeSign
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_negativeSign);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_negativeSign), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x06005017 RID: 20503 RVA: 0x001B20D8 File Offset: 0x001B02D8
		// (set) Token: 0x06005018 RID: 20504 RVA: 0x001B2101 File Offset: 0x001B0301
		public unsafe string numberDecimalSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberDecimalSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberDecimalSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06005019 RID: 20505 RVA: 0x001B2128 File Offset: 0x001B0328
		// (set) Token: 0x0600501A RID: 20506 RVA: 0x001B2151 File Offset: 0x001B0351
		public unsafe string numberGroupSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberGroupSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberGroupSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x0600501B RID: 20507 RVA: 0x001B2178 File Offset: 0x001B0378
		// (set) Token: 0x0600501C RID: 20508 RVA: 0x001B21A1 File Offset: 0x001B03A1
		public unsafe string currencyGroupSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyGroupSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x0600501D RID: 20509 RVA: 0x001B21C8 File Offset: 0x001B03C8
		// (set) Token: 0x0600501E RID: 20510 RVA: 0x001B21F1 File Offset: 0x001B03F1
		public unsafe string currencyDecimalSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x0600501F RID: 20511 RVA: 0x001B2218 File Offset: 0x001B0418
		// (set) Token: 0x06005020 RID: 20512 RVA: 0x001B2241 File Offset: 0x001B0441
		public unsafe string currencySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06005021 RID: 20513 RVA: 0x001B2268 File Offset: 0x001B0468
		// (set) Token: 0x06005022 RID: 20514 RVA: 0x001B2291 File Offset: 0x001B0491
		public unsafe string ansiCurrencySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_ansiCurrencySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_ansiCurrencySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06005023 RID: 20515 RVA: 0x001B22B8 File Offset: 0x001B04B8
		// (set) Token: 0x06005024 RID: 20516 RVA: 0x001B22E1 File Offset: 0x001B04E1
		public unsafe string nanSymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_nanSymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_nanSymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x06005025 RID: 20517 RVA: 0x001B2308 File Offset: 0x001B0508
		// (set) Token: 0x06005026 RID: 20518 RVA: 0x001B2331 File Offset: 0x001B0531
		public unsafe string positiveInfinitySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_positiveInfinitySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_positiveInfinitySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x06005027 RID: 20519 RVA: 0x001B2358 File Offset: 0x001B0558
		// (set) Token: 0x06005028 RID: 20520 RVA: 0x001B2381 File Offset: 0x001B0581
		public unsafe string negativeInfinitySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_negativeInfinitySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_negativeInfinitySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x06005029 RID: 20521 RVA: 0x001B23A8 File Offset: 0x001B05A8
		// (set) Token: 0x0600502A RID: 20522 RVA: 0x001B23D1 File Offset: 0x001B05D1
		public unsafe string percentDecimalSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentDecimalSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentDecimalSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x0600502B RID: 20523 RVA: 0x001B23F8 File Offset: 0x001B05F8
		// (set) Token: 0x0600502C RID: 20524 RVA: 0x001B2421 File Offset: 0x001B0621
		public unsafe string percentGroupSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentGroupSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentGroupSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x0600502D RID: 20525 RVA: 0x001B2448 File Offset: 0x001B0648
		// (set) Token: 0x0600502E RID: 20526 RVA: 0x001B2471 File Offset: 0x001B0671
		public unsafe string percentSymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentSymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentSymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x001B2498 File Offset: 0x001B0698
		// (set) Token: 0x06005030 RID: 20528 RVA: 0x001B24C1 File Offset: 0x001B06C1
		public unsafe string perMilleSymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_perMilleSymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_perMilleSymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x06005031 RID: 20529 RVA: 0x001B24E8 File Offset: 0x001B06E8
		// (set) Token: 0x06005032 RID: 20530 RVA: 0x001B251C File Offset: 0x001B071C
		public unsafe Il2CppStringArray nativeDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_nativeDigits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_nativeDigits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x06005033 RID: 20531 RVA: 0x001B2544 File Offset: 0x001B0744
		// (set) Token: 0x06005034 RID: 20532 RVA: 0x001B256C File Offset: 0x001B076C
		public unsafe int m_dataItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_dataItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_dataItem)) = value;
			}
		}

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x06005035 RID: 20533 RVA: 0x001B2590 File Offset: 0x001B0790
		// (set) Token: 0x06005036 RID: 20534 RVA: 0x001B25B8 File Offset: 0x001B07B8
		public unsafe int numberDecimalDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberDecimalDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberDecimalDigits)) = value;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x06005037 RID: 20535 RVA: 0x001B25DC File Offset: 0x001B07DC
		// (set) Token: 0x06005038 RID: 20536 RVA: 0x001B2604 File Offset: 0x001B0804
		public unsafe int currencyDecimalDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyDecimalDigits)) = value;
			}
		}

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x06005039 RID: 20537 RVA: 0x001B2628 File Offset: 0x001B0828
		// (set) Token: 0x0600503A RID: 20538 RVA: 0x001B2650 File Offset: 0x001B0850
		public unsafe int currencyPositivePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyPositivePattern);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyPositivePattern)) = value;
			}
		}

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x0600503B RID: 20539 RVA: 0x001B2674 File Offset: 0x001B0874
		// (set) Token: 0x0600503C RID: 20540 RVA: 0x001B269C File Offset: 0x001B089C
		public unsafe int currencyNegativePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyNegativePattern);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_currencyNegativePattern)) = value;
			}
		}

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x0600503D RID: 20541 RVA: 0x001B26C0 File Offset: 0x001B08C0
		// (set) Token: 0x0600503E RID: 20542 RVA: 0x001B26E8 File Offset: 0x001B08E8
		public unsafe int numberNegativePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberNegativePattern);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_numberNegativePattern)) = value;
			}
		}

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x0600503F RID: 20543 RVA: 0x001B270C File Offset: 0x001B090C
		// (set) Token: 0x06005040 RID: 20544 RVA: 0x001B2734 File Offset: 0x001B0934
		public unsafe int percentPositivePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentPositivePattern);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentPositivePattern)) = value;
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x06005041 RID: 20545 RVA: 0x001B2758 File Offset: 0x001B0958
		// (set) Token: 0x06005042 RID: 20546 RVA: 0x001B2780 File Offset: 0x001B0980
		public unsafe int percentNegativePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentNegativePattern);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentNegativePattern)) = value;
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x06005043 RID: 20547 RVA: 0x001B27A4 File Offset: 0x001B09A4
		// (set) Token: 0x06005044 RID: 20548 RVA: 0x001B27CC File Offset: 0x001B09CC
		public unsafe int percentDecimalDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentDecimalDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_percentDecimalDigits)) = value;
			}
		}

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06005045 RID: 20549 RVA: 0x001B27F0 File Offset: 0x001B09F0
		// (set) Token: 0x06005046 RID: 20550 RVA: 0x001B2818 File Offset: 0x001B0A18
		public unsafe int digitSubstitution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_digitSubstitution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_digitSubstitution)) = value;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06005047 RID: 20551 RVA: 0x001B283C File Offset: 0x001B0A3C
		// (set) Token: 0x06005048 RID: 20552 RVA: 0x001B2864 File Offset: 0x001B0A64
		public unsafe bool isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_isReadOnly)) = value;
			}
		}

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06005049 RID: 20553 RVA: 0x001B2888 File Offset: 0x001B0A88
		// (set) Token: 0x0600504A RID: 20554 RVA: 0x001B28B0 File Offset: 0x001B0AB0
		public unsafe bool m_useUserOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_useUserOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_useUserOverride)) = value;
			}
		}

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x0600504B RID: 20555 RVA: 0x001B28D4 File Offset: 0x001B0AD4
		// (set) Token: 0x0600504C RID: 20556 RVA: 0x001B28FC File Offset: 0x001B0AFC
		public unsafe bool m_isInvariant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_isInvariant);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_m_isInvariant)) = value;
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x0600504D RID: 20557 RVA: 0x001B2920 File Offset: 0x001B0B20
		// (set) Token: 0x0600504E RID: 20558 RVA: 0x001B2948 File Offset: 0x001B0B48
		public unsafe bool validForParseAsNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_validForParseAsNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_validForParseAsNumber)) = value;
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x0600504F RID: 20559 RVA: 0x001B296C File Offset: 0x001B0B6C
		// (set) Token: 0x06005050 RID: 20560 RVA: 0x001B2994 File Offset: 0x001B0B94
		public unsafe bool validForParseAsCurrency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_validForParseAsCurrency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumberFormatInfo.NativeFieldInfoPtr_validForParseAsCurrency)) = value;
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06005051 RID: 20561 RVA: 0x001B29B8 File Offset: 0x001B0BB8
		// (set) Token: 0x06005052 RID: 20562 RVA: 0x001B29D6 File Offset: 0x001B0BD6
		public unsafe static NumberStyles InvalidNumberStyles
		{
			get
			{
				NumberStyles numberStyles;
				IL2CPP.il2cpp_field_static_get_value(NumberFormatInfo.NativeFieldInfoPtr_InvalidNumberStyles, (void*)(&numberStyles));
				return numberStyles;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NumberFormatInfo.NativeFieldInfoPtr_InvalidNumberStyles, (void*)(&value));
			}
		}

		// Token: 0x040043CB RID: 17355
		private static readonly IntPtr NativeFieldInfoPtr_invariantInfo;

		// Token: 0x040043CC RID: 17356
		private static readonly IntPtr NativeFieldInfoPtr_numberGroupSizes;

		// Token: 0x040043CD RID: 17357
		private static readonly IntPtr NativeFieldInfoPtr_currencyGroupSizes;

		// Token: 0x040043CE RID: 17358
		private static readonly IntPtr NativeFieldInfoPtr_percentGroupSizes;

		// Token: 0x040043CF RID: 17359
		private static readonly IntPtr NativeFieldInfoPtr_positiveSign;

		// Token: 0x040043D0 RID: 17360
		private static readonly IntPtr NativeFieldInfoPtr_negativeSign;

		// Token: 0x040043D1 RID: 17361
		private static readonly IntPtr NativeFieldInfoPtr_numberDecimalSeparator;

		// Token: 0x040043D2 RID: 17362
		private static readonly IntPtr NativeFieldInfoPtr_numberGroupSeparator;

		// Token: 0x040043D3 RID: 17363
		private static readonly IntPtr NativeFieldInfoPtr_currencyGroupSeparator;

		// Token: 0x040043D4 RID: 17364
		private static readonly IntPtr NativeFieldInfoPtr_currencyDecimalSeparator;

		// Token: 0x040043D5 RID: 17365
		private static readonly IntPtr NativeFieldInfoPtr_currencySymbol;

		// Token: 0x040043D6 RID: 17366
		private static readonly IntPtr NativeFieldInfoPtr_ansiCurrencySymbol;

		// Token: 0x040043D7 RID: 17367
		private static readonly IntPtr NativeFieldInfoPtr_nanSymbol;

		// Token: 0x040043D8 RID: 17368
		private static readonly IntPtr NativeFieldInfoPtr_positiveInfinitySymbol;

		// Token: 0x040043D9 RID: 17369
		private static readonly IntPtr NativeFieldInfoPtr_negativeInfinitySymbol;

		// Token: 0x040043DA RID: 17370
		private static readonly IntPtr NativeFieldInfoPtr_percentDecimalSeparator;

		// Token: 0x040043DB RID: 17371
		private static readonly IntPtr NativeFieldInfoPtr_percentGroupSeparator;

		// Token: 0x040043DC RID: 17372
		private static readonly IntPtr NativeFieldInfoPtr_percentSymbol;

		// Token: 0x040043DD RID: 17373
		private static readonly IntPtr NativeFieldInfoPtr_perMilleSymbol;

		// Token: 0x040043DE RID: 17374
		private static readonly IntPtr NativeFieldInfoPtr_nativeDigits;

		// Token: 0x040043DF RID: 17375
		private static readonly IntPtr NativeFieldInfoPtr_m_dataItem;

		// Token: 0x040043E0 RID: 17376
		private static readonly IntPtr NativeFieldInfoPtr_numberDecimalDigits;

		// Token: 0x040043E1 RID: 17377
		private static readonly IntPtr NativeFieldInfoPtr_currencyDecimalDigits;

		// Token: 0x040043E2 RID: 17378
		private static readonly IntPtr NativeFieldInfoPtr_currencyPositivePattern;

		// Token: 0x040043E3 RID: 17379
		private static readonly IntPtr NativeFieldInfoPtr_currencyNegativePattern;

		// Token: 0x040043E4 RID: 17380
		private static readonly IntPtr NativeFieldInfoPtr_numberNegativePattern;

		// Token: 0x040043E5 RID: 17381
		private static readonly IntPtr NativeFieldInfoPtr_percentPositivePattern;

		// Token: 0x040043E6 RID: 17382
		private static readonly IntPtr NativeFieldInfoPtr_percentNegativePattern;

		// Token: 0x040043E7 RID: 17383
		private static readonly IntPtr NativeFieldInfoPtr_percentDecimalDigits;

		// Token: 0x040043E8 RID: 17384
		private static readonly IntPtr NativeFieldInfoPtr_digitSubstitution;

		// Token: 0x040043E9 RID: 17385
		private static readonly IntPtr NativeFieldInfoPtr_isReadOnly;

		// Token: 0x040043EA RID: 17386
		private static readonly IntPtr NativeFieldInfoPtr_m_useUserOverride;

		// Token: 0x040043EB RID: 17387
		private static readonly IntPtr NativeFieldInfoPtr_m_isInvariant;

		// Token: 0x040043EC RID: 17388
		private static readonly IntPtr NativeFieldInfoPtr_validForParseAsNumber;

		// Token: 0x040043ED RID: 17389
		private static readonly IntPtr NativeFieldInfoPtr_validForParseAsCurrency;

		// Token: 0x040043EE RID: 17390
		private static readonly IntPtr NativeFieldInfoPtr_InvalidNumberStyles;

		// Token: 0x040043EF RID: 17391
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040043F0 RID: 17392
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0;

		// Token: 0x040043F1 RID: 17393
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0;

		// Token: 0x040043F2 RID: 17394
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x040043F3 RID: 17395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CultureData_0;

		// Token: 0x040043F4 RID: 17396
		private static readonly IntPtr NativeMethodInfoPtr_VerifyWritable_Private_Void_0;

		// Token: 0x040043F5 RID: 17397
		private static readonly IntPtr NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_NumberFormatInfo_0;

		// Token: 0x040043F6 RID: 17398
		private static readonly IntPtr NativeMethodInfoPtr_GetInstance_Public_Static_NumberFormatInfo_IFormatProvider_0;

		// Token: 0x040043F7 RID: 17399
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x040043F8 RID: 17400
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyDecimalDigits_Public_get_Int32_0;

		// Token: 0x040043F9 RID: 17401
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyDecimalSeparator_Public_get_String_0;

		// Token: 0x040043FA RID: 17402
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0;

		// Token: 0x040043FB RID: 17403
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyGroupSizes_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040043FC RID: 17404
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberGroupSizes_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040043FD RID: 17405
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentGroupSizes_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040043FE RID: 17406
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyGroupSeparator_Public_get_String_0;

		// Token: 0x040043FF RID: 17407
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencySymbol_Public_get_String_0;

		// Token: 0x04004400 RID: 17408
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_NumberFormatInfo_0;

		// Token: 0x04004401 RID: 17409
		private static readonly IntPtr NativeMethodInfoPtr_get_NaNSymbol_Public_get_String_0;

		// Token: 0x04004402 RID: 17410
		private static readonly IntPtr NativeMethodInfoPtr_set_NaNSymbol_Public_set_Void_String_0;

		// Token: 0x04004403 RID: 17411
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyNegativePattern_Public_get_Int32_0;

		// Token: 0x04004404 RID: 17412
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberNegativePattern_Public_get_Int32_0;

		// Token: 0x04004405 RID: 17413
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentPositivePattern_Public_get_Int32_0;

		// Token: 0x04004406 RID: 17414
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentNegativePattern_Public_get_Int32_0;

		// Token: 0x04004407 RID: 17415
		private static readonly IntPtr NativeMethodInfoPtr_get_NegativeInfinitySymbol_Public_get_String_0;

		// Token: 0x04004408 RID: 17416
		private static readonly IntPtr NativeMethodInfoPtr_get_NegativeSign_Public_get_String_0;

		// Token: 0x04004409 RID: 17417
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberDecimalDigits_Public_get_Int32_0;

		// Token: 0x0400440A RID: 17418
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberDecimalSeparator_Public_get_String_0;

		// Token: 0x0400440B RID: 17419
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberGroupSeparator_Public_get_String_0;

		// Token: 0x0400440C RID: 17420
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyPositivePattern_Public_get_Int32_0;

		// Token: 0x0400440D RID: 17421
		private static readonly IntPtr NativeMethodInfoPtr_get_PositiveInfinitySymbol_Public_get_String_0;

		// Token: 0x0400440E RID: 17422
		private static readonly IntPtr NativeMethodInfoPtr_get_PositiveSign_Public_get_String_0;

		// Token: 0x0400440F RID: 17423
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentDecimalDigits_Public_get_Int32_0;

		// Token: 0x04004410 RID: 17424
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentDecimalSeparator_Public_get_String_0;

		// Token: 0x04004411 RID: 17425
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentGroupSeparator_Public_get_String_0;

		// Token: 0x04004412 RID: 17426
		private static readonly IntPtr NativeMethodInfoPtr_get_PercentSymbol_Public_get_String_0;

		// Token: 0x04004413 RID: 17427
		private static readonly IntPtr NativeMethodInfoPtr_get_PerMilleSymbol_Public_get_String_0;

		// Token: 0x04004414 RID: 17428
		private static readonly IntPtr NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0;

		// Token: 0x04004415 RID: 17429
		private static readonly IntPtr NativeMethodInfoPtr_ReadOnly_Public_Static_NumberFormatInfo_NumberFormatInfo_0;

		// Token: 0x04004416 RID: 17430
		private static readonly IntPtr NativeMethodInfoPtr_ValidateParseStyleInteger_Internal_Static_Void_NumberStyles_0;

		// Token: 0x04004417 RID: 17431
		private static readonly IntPtr NativeMethodInfoPtr_ValidateParseStyleFloatingPoint_Internal_Static_Void_NumberStyles_0;
	}
}
