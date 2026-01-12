using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security.Claims
{
	// Token: 0x020003F1 RID: 1009
	[Serializable]
	public class Claim : Object
	{
		// Token: 0x0600314D RID: 12621 RVA: 0x001151C8 File Offset: 0x001133C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316606, XrefRangeEnd = 1316607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Claim>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(valueType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(issuer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalIssuer);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x001152A4 File Offset: 0x001134A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1316634, RefRangeEnd = 1316636, XrefRangeStart = 1316607, XrefRangeEnd = 1316634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject, string propertyKey, string propertyValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Claim>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(valueType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(issuer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalIssuer);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subject);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyKey);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_String_ClaimsIdentity_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x001153B0 File Offset: 0x001135B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1316685, RefRangeEnd = 1316686, XrefRangeStart = 1316636, XrefRangeEnd = 1316685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Claim(Claim other, ClaimsIdentity subject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Claim>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr__ctor_Protected_Void_Claim_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x0011542C File Offset: 0x0011362C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316686, XrefRangeEnd = 1316692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializedMethod(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06003151 RID: 12625 RVA: 0x0011548C File Offset: 0x0011368C
		public unsafe IDictionary<string, string> Properties
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1316703, RefRangeEnd = 1316704, XrefRangeStart = 1316692, XrefRangeEnd = 1316703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003152 RID: 12626 RVA: 0x001154E4 File Offset: 0x001136E4
		// (set) Token: 0x06003153 RID: 12627 RVA: 0x0011553C File Offset: 0x0011373C
		public unsafe ClaimsIdentity Subject
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_get_Subject_Public_get_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_set_Subject_Internal_set_Void_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003154 RID: 12628 RVA: 0x00115598 File Offset: 0x00113798
		public unsafe string Type
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_get_Type_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x001155E4 File Offset: 0x001137E4
		public unsafe string Value
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Claim.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x00115630 File Offset: 0x00113830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316704, XrefRangeEnd = 1316708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Claim Clone(ClaimsIdentity identity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Claim.NativeMethodInfoPtr_Clone_Public_Virtual_New_Claim_ClaimsIdentity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Claim>(intPtr3) : null;
			}
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x001156A8 File Offset: 0x001138A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316708, XrefRangeEnd = 1316715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Claim.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003158 RID: 12632 RVA: 0x00115700 File Offset: 0x00113900
		// Note: this type is marked as 'beforefieldinit'.
		static Claim()
		{
			Il2CppClassPointerStore<Claim>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Claims", "Claim");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Claim>.NativeClassPtr);
			Claim.NativeFieldInfoPtr_m_issuer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_issuer");
			Claim.NativeFieldInfoPtr_m_originalIssuer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_originalIssuer");
			Claim.NativeFieldInfoPtr_m_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_type");
			Claim.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_value");
			Claim.NativeFieldInfoPtr_m_valueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_valueType");
			Claim.NativeFieldInfoPtr_m_userSerializationData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_userSerializationData");
			Claim.NativeFieldInfoPtr_m_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_properties");
			Claim.NativeFieldInfoPtr_m_propertyLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_propertyLock");
			Claim.NativeFieldInfoPtr_m_subject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Claim>.NativeClassPtr, "m_subject");
			Claim.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670253);
			Claim.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_String_ClaimsIdentity_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670254);
			Claim.NativeMethodInfoPtr__ctor_Protected_Void_Claim_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670255);
			Claim.NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670256);
			Claim.NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670257);
			Claim.NativeMethodInfoPtr_get_Subject_Public_get_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670258);
			Claim.NativeMethodInfoPtr_set_Subject_Internal_set_Void_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670259);
			Claim.NativeMethodInfoPtr_get_Type_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670260);
			Claim.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670261);
			Claim.NativeMethodInfoPtr_Clone_Public_Virtual_New_Claim_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670262);
			Claim.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Claim>.NativeClassPtr, 100670263);
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x0000215C File Offset: 0x0000035C
		public Claim(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x001158C0 File Offset: 0x00113AC0
		// (set) Token: 0x0600315B RID: 12635 RVA: 0x001158E9 File Offset: 0x00113AE9
		public unsafe string m_issuer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_issuer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_issuer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x00115910 File Offset: 0x00113B10
		// (set) Token: 0x0600315D RID: 12637 RVA: 0x00115939 File Offset: 0x00113B39
		public unsafe string m_originalIssuer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_originalIssuer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_originalIssuer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x00115960 File Offset: 0x00113B60
		// (set) Token: 0x0600315F RID: 12639 RVA: 0x00115989 File Offset: 0x00113B89
		public unsafe string m_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003160 RID: 12640 RVA: 0x001159B0 File Offset: 0x00113BB0
		// (set) Token: 0x06003161 RID: 12641 RVA: 0x001159D9 File Offset: 0x00113BD9
		public unsafe string m_value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x00115A00 File Offset: 0x00113C00
		// (set) Token: 0x06003163 RID: 12643 RVA: 0x00115A29 File Offset: 0x00113C29
		public unsafe string m_valueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_valueType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_valueType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x00115A50 File Offset: 0x00113C50
		// (set) Token: 0x06003165 RID: 12645 RVA: 0x00115A84 File Offset: 0x00113C84
		public unsafe Il2CppStructArray<byte> m_userSerializationData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_userSerializationData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_userSerializationData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x00115AAC File Offset: 0x00113CAC
		// (set) Token: 0x06003167 RID: 12647 RVA: 0x00115AE0 File Offset: 0x00113CE0
		public unsafe Dictionary<string, string> m_properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x00115B08 File Offset: 0x00113D08
		// (set) Token: 0x06003169 RID: 12649 RVA: 0x00115B3C File Offset: 0x00113D3C
		public unsafe Object m_propertyLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_propertyLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_propertyLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x00115B64 File Offset: 0x00113D64
		// (set) Token: 0x0600316B RID: 12651 RVA: 0x00115B98 File Offset: 0x00113D98
		public unsafe ClaimsIdentity m_subject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_subject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Claim.NativeFieldInfoPtr_m_subject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002B40 RID: 11072
		private static readonly IntPtr NativeFieldInfoPtr_m_issuer;

		// Token: 0x04002B41 RID: 11073
		private static readonly IntPtr NativeFieldInfoPtr_m_originalIssuer;

		// Token: 0x04002B42 RID: 11074
		private static readonly IntPtr NativeFieldInfoPtr_m_type;

		// Token: 0x04002B43 RID: 11075
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04002B44 RID: 11076
		private static readonly IntPtr NativeFieldInfoPtr_m_valueType;

		// Token: 0x04002B45 RID: 11077
		private static readonly IntPtr NativeFieldInfoPtr_m_userSerializationData;

		// Token: 0x04002B46 RID: 11078
		private static readonly IntPtr NativeFieldInfoPtr_m_properties;

		// Token: 0x04002B47 RID: 11079
		private static readonly IntPtr NativeFieldInfoPtr_m_propertyLock;

		// Token: 0x04002B48 RID: 11080
		private static readonly IntPtr NativeFieldInfoPtr_m_subject;

		// Token: 0x04002B49 RID: 11081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_ClaimsIdentity_0;

		// Token: 0x04002B4A RID: 11082
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_String_String_ClaimsIdentity_String_String_0;

		// Token: 0x04002B4B RID: 11083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Claim_ClaimsIdentity_0;

		// Token: 0x04002B4C RID: 11084
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0;

		// Token: 0x04002B4D RID: 11085
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_IDictionary_2_String_String_0;

		// Token: 0x04002B4E RID: 11086
		private static readonly IntPtr NativeMethodInfoPtr_get_Subject_Public_get_ClaimsIdentity_0;

		// Token: 0x04002B4F RID: 11087
		private static readonly IntPtr NativeMethodInfoPtr_set_Subject_Internal_set_Void_ClaimsIdentity_0;

		// Token: 0x04002B50 RID: 11088
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_String_0;

		// Token: 0x04002B51 RID: 11089
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x04002B52 RID: 11090
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Claim_ClaimsIdentity_0;

		// Token: 0x04002B53 RID: 11091
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
