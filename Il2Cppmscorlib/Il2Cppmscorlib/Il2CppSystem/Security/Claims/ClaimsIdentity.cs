using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.Claims
{
	// Token: 0x020003F2 RID: 1010
	[Serializable]
	public class ClaimsIdentity : Object
	{
		// Token: 0x0600316C RID: 12652 RVA: 0x00115BC0 File Offset: 0x00113DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316768, XrefRangeEnd = 1316769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClaimsIdentity()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x00115C0C File Offset: 0x00113E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316769, XrefRangeEnd = 1316770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClaimsIdentity(IEnumerable<Claim> claims)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(claims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Claim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x00115C70 File Offset: 0x00113E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316770, XrefRangeEnd = 1316771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(claims);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(authenticationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nameType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(roleType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IIdentity_IEnumerable_1_Claim_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x00115D34 File Offset: 0x00113F34
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1316856, RefRangeEnd = 1316863, XrefRangeStart = 1316771, XrefRangeEnd = 1316856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType, bool checkAuthType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(claims);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(authenticationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nameType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(roleType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkAuthType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr__ctor_Internal_Void_IIdentity_IEnumerable_1_Claim_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x00115E0C File Offset: 0x0011400C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316863, XrefRangeEnd = 1316891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClaimsIdentity(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06003171 RID: 12657 RVA: 0x00115E8C File Offset: 0x0011408C
		public unsafe virtual string AuthenticationType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x00115EE4 File Offset: 0x001140E4
		// (set) Token: 0x06003173 RID: 12659 RVA: 0x00115F3C File Offset: 0x0011413C
		public unsafe ClaimsIdentity Actor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_get_Actor_Public_get_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1316902, RefRangeEnd = 1316903, XrefRangeStart = 1316891, XrefRangeEnd = 1316902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_set_Actor_Public_set_Void_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06003174 RID: 12660 RVA: 0x00115F98 File Offset: 0x00114198
		public unsafe virtual IEnumerable<Claim> Claims
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316903, XrefRangeEnd = 1316909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_get_Claims_Public_Virtual_New_get_IEnumerable_1_Claim_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Claim>>(intPtr3) : null;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06003175 RID: 12661 RVA: 0x00115FFC File Offset: 0x001141FC
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x00116054 File Offset: 0x00114254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316909, XrefRangeEnd = 1316922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ClaimsIdentity Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_Clone_Public_Virtual_New_ClaimsIdentity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr3) : null;
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x001160B8 File Offset: 0x001142B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1316945, RefRangeEnd = 1316947, XrefRangeStart = 1316922, XrefRangeEnd = 1316945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SafeAddClaims(IEnumerable<Claim> claims)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(claims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_SafeAddClaims_Private_Void_IEnumerable_1_Claim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x00116114 File Offset: 0x00114314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316947, XrefRangeEnd = 1316953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SafeAddClaim(Claim claim)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(claim);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_SafeAddClaim_Private_Void_Claim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x00116170 File Offset: 0x00114370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316953, XrefRangeEnd = 1316966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Claim FindFirst(string type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_FindFirst_Public_Virtual_New_Claim_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Claim>(intPtr3) : null;
			}
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x001161E8 File Offset: 0x001143E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316966, XrefRangeEnd = 1316973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSerializingMethod(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_OnSerializingMethod_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x00116248 File Offset: 0x00114448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316973, XrefRangeEnd = 1316987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializedMethod(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x001162A8 File Offset: 0x001144A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316987, XrefRangeEnd = 1317004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializingMethod(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_OnDeserializingMethod_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x00116308 File Offset: 0x00114508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317004, XrefRangeEnd = 1317062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClaimsIdentity.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x0011638C File Offset: 0x0011458C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1317099, RefRangeEnd = 1317101, XrefRangeStart = 1317062, XrefRangeEnd = 1317099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeClaims(string serializedClaims)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(serializedClaims);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_DeserializeClaims_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x001163E8 File Offset: 0x001145E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1317120, RefRangeEnd = 1317122, XrefRangeStart = 1317101, XrefRangeEnd = 1317120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string SerializeClaims()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_SerializeClaims_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x00116434 File Offset: 0x00114634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317122, XrefRangeEnd = 1317123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCircular(ClaimsIdentity subject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_IsCircular_Private_Boolean_ClaimsIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x0011649C File Offset: 0x0011469C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317219, RefRangeEnd = 1317220, XrefRangeStart = 1317123, XrefRangeEnd = 1317219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Deserialize(SerializationInfo info, StreamingContext context, bool useContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity.NativeMethodInfoPtr_Deserialize_Private_Void_SerializationInfo_StreamingContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x00116528 File Offset: 0x00114728
		// Note: this type is marked as 'beforefieldinit'.
		static ClaimsIdentity()
		{
			Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Claims", "ClaimsIdentity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr);
			ClaimsIdentity.NativeFieldInfoPtr_m_userSerializationData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_userSerializationData");
			ClaimsIdentity.NativeFieldInfoPtr_m_instanceClaims = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_instanceClaims");
			ClaimsIdentity.NativeFieldInfoPtr_m_externalClaims = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_externalClaims");
			ClaimsIdentity.NativeFieldInfoPtr_m_nameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_nameType");
			ClaimsIdentity.NativeFieldInfoPtr_m_roleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_roleType");
			ClaimsIdentity.NativeFieldInfoPtr_m_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_version");
			ClaimsIdentity.NativeFieldInfoPtr_m_actor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_actor");
			ClaimsIdentity.NativeFieldInfoPtr_m_authenticationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_authenticationType");
			ClaimsIdentity.NativeFieldInfoPtr_m_bootstrapContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_bootstrapContext");
			ClaimsIdentity.NativeFieldInfoPtr_m_label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_label");
			ClaimsIdentity.NativeFieldInfoPtr_m_serializedNameType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_serializedNameType");
			ClaimsIdentity.NativeFieldInfoPtr_m_serializedRoleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_serializedRoleType");
			ClaimsIdentity.NativeFieldInfoPtr_m_serializedClaims = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "m_serializedClaims");
			ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670264);
			ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670265);
			ClaimsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IIdentity_IEnumerable_1_Claim_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670266);
			ClaimsIdentity.NativeMethodInfoPtr__ctor_Internal_Void_IIdentity_IEnumerable_1_Claim_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670267);
			ClaimsIdentity.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670268);
			ClaimsIdentity.NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670269);
			ClaimsIdentity.NativeMethodInfoPtr_get_Actor_Public_get_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670270);
			ClaimsIdentity.NativeMethodInfoPtr_set_Actor_Public_set_Void_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670271);
			ClaimsIdentity.NativeMethodInfoPtr_get_Claims_Public_Virtual_New_get_IEnumerable_1_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670272);
			ClaimsIdentity.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670273);
			ClaimsIdentity.NativeMethodInfoPtr_Clone_Public_Virtual_New_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670274);
			ClaimsIdentity.NativeMethodInfoPtr_SafeAddClaims_Private_Void_IEnumerable_1_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670275);
			ClaimsIdentity.NativeMethodInfoPtr_SafeAddClaim_Private_Void_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670276);
			ClaimsIdentity.NativeMethodInfoPtr_FindFirst_Public_Virtual_New_Claim_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670277);
			ClaimsIdentity.NativeMethodInfoPtr_OnSerializingMethod_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670278);
			ClaimsIdentity.NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670279);
			ClaimsIdentity.NativeMethodInfoPtr_OnDeserializingMethod_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670280);
			ClaimsIdentity.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670281);
			ClaimsIdentity.NativeMethodInfoPtr_DeserializeClaims_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670282);
			ClaimsIdentity.NativeMethodInfoPtr_SerializeClaims_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670283);
			ClaimsIdentity.NativeMethodInfoPtr_IsCircular_Private_Boolean_ClaimsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670284);
			ClaimsIdentity.NativeMethodInfoPtr_Deserialize_Private_Void_SerializationInfo_StreamingContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, 100670285);
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x0000215C File Offset: 0x0000035C
		public ClaimsIdentity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06003184 RID: 12676 RVA: 0x00116814 File Offset: 0x00114A14
		// (set) Token: 0x06003185 RID: 12677 RVA: 0x00116848 File Offset: 0x00114A48
		public unsafe Il2CppStructArray<byte> m_userSerializationData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_userSerializationData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_userSerializationData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x00116870 File Offset: 0x00114A70
		// (set) Token: 0x06003187 RID: 12679 RVA: 0x001168A4 File Offset: 0x00114AA4
		public unsafe List<Claim> m_instanceClaims
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_instanceClaims);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Claim>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_instanceClaims), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06003188 RID: 12680 RVA: 0x001168CC File Offset: 0x00114ACC
		// (set) Token: 0x06003189 RID: 12681 RVA: 0x00116900 File Offset: 0x00114B00
		public unsafe Collection<IEnumerable<Claim>> m_externalClaims
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_externalClaims);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collection<IEnumerable<Claim>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_externalClaims), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x00116928 File Offset: 0x00114B28
		// (set) Token: 0x0600318B RID: 12683 RVA: 0x00116951 File Offset: 0x00114B51
		public unsafe string m_nameType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_nameType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_nameType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x00116978 File Offset: 0x00114B78
		// (set) Token: 0x0600318D RID: 12685 RVA: 0x001169A1 File Offset: 0x00114BA1
		public unsafe string m_roleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_roleType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_roleType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600318E RID: 12686 RVA: 0x001169C8 File Offset: 0x00114BC8
		// (set) Token: 0x0600318F RID: 12687 RVA: 0x001169F1 File Offset: 0x00114BF1
		public unsafe string m_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06003190 RID: 12688 RVA: 0x00116A18 File Offset: 0x00114C18
		// (set) Token: 0x06003191 RID: 12689 RVA: 0x00116A4C File Offset: 0x00114C4C
		public unsafe ClaimsIdentity m_actor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_actor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_actor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06003192 RID: 12690 RVA: 0x00116A74 File Offset: 0x00114C74
		// (set) Token: 0x06003193 RID: 12691 RVA: 0x00116A9D File Offset: 0x00114C9D
		public unsafe string m_authenticationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_authenticationType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_authenticationType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06003194 RID: 12692 RVA: 0x00116AC4 File Offset: 0x00114CC4
		// (set) Token: 0x06003195 RID: 12693 RVA: 0x00116AF8 File Offset: 0x00114CF8
		public unsafe Object m_bootstrapContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_bootstrapContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_bootstrapContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06003196 RID: 12694 RVA: 0x00116B20 File Offset: 0x00114D20
		// (set) Token: 0x06003197 RID: 12695 RVA: 0x00116B49 File Offset: 0x00114D49
		public unsafe string m_label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_label);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_label), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06003198 RID: 12696 RVA: 0x00116B70 File Offset: 0x00114D70
		// (set) Token: 0x06003199 RID: 12697 RVA: 0x00116B99 File Offset: 0x00114D99
		public unsafe string m_serializedNameType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedNameType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedNameType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600319A RID: 12698 RVA: 0x00116BC0 File Offset: 0x00114DC0
		// (set) Token: 0x0600319B RID: 12699 RVA: 0x00116BE9 File Offset: 0x00114DE9
		public unsafe string m_serializedRoleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedRoleType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedRoleType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600319C RID: 12700 RVA: 0x00116C10 File Offset: 0x00114E10
		// (set) Token: 0x0600319D RID: 12701 RVA: 0x00116C39 File Offset: 0x00114E39
		public unsafe string m_serializedClaims
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedClaims);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity.NativeFieldInfoPtr_m_serializedClaims), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002B54 RID: 11092
		private static readonly IntPtr NativeFieldInfoPtr_m_userSerializationData;

		// Token: 0x04002B55 RID: 11093
		private static readonly IntPtr NativeFieldInfoPtr_m_instanceClaims;

		// Token: 0x04002B56 RID: 11094
		private static readonly IntPtr NativeFieldInfoPtr_m_externalClaims;

		// Token: 0x04002B57 RID: 11095
		private static readonly IntPtr NativeFieldInfoPtr_m_nameType;

		// Token: 0x04002B58 RID: 11096
		private static readonly IntPtr NativeFieldInfoPtr_m_roleType;

		// Token: 0x04002B59 RID: 11097
		private static readonly IntPtr NativeFieldInfoPtr_m_version;

		// Token: 0x04002B5A RID: 11098
		private static readonly IntPtr NativeFieldInfoPtr_m_actor;

		// Token: 0x04002B5B RID: 11099
		private static readonly IntPtr NativeFieldInfoPtr_m_authenticationType;

		// Token: 0x04002B5C RID: 11100
		private static readonly IntPtr NativeFieldInfoPtr_m_bootstrapContext;

		// Token: 0x04002B5D RID: 11101
		private static readonly IntPtr NativeFieldInfoPtr_m_label;

		// Token: 0x04002B5E RID: 11102
		private static readonly IntPtr NativeFieldInfoPtr_m_serializedNameType;

		// Token: 0x04002B5F RID: 11103
		private static readonly IntPtr NativeFieldInfoPtr_m_serializedRoleType;

		// Token: 0x04002B60 RID: 11104
		private static readonly IntPtr NativeFieldInfoPtr_m_serializedClaims;

		// Token: 0x04002B61 RID: 11105
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002B62 RID: 11106
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Claim_0;

		// Token: 0x04002B63 RID: 11107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IIdentity_IEnumerable_1_Claim_String_String_String_0;

		// Token: 0x04002B64 RID: 11108
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IIdentity_IEnumerable_1_Claim_String_String_String_Boolean_0;

		// Token: 0x04002B65 RID: 11109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002B66 RID: 11110
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_New_get_String_0;

		// Token: 0x04002B67 RID: 11111
		private static readonly IntPtr NativeMethodInfoPtr_get_Actor_Public_get_ClaimsIdentity_0;

		// Token: 0x04002B68 RID: 11112
		private static readonly IntPtr NativeMethodInfoPtr_set_Actor_Public_set_Void_ClaimsIdentity_0;

		// Token: 0x04002B69 RID: 11113
		private static readonly IntPtr NativeMethodInfoPtr_get_Claims_Public_Virtual_New_get_IEnumerable_1_Claim_0;

		// Token: 0x04002B6A RID: 11114
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x04002B6B RID: 11115
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_ClaimsIdentity_0;

		// Token: 0x04002B6C RID: 11116
		private static readonly IntPtr NativeMethodInfoPtr_SafeAddClaims_Private_Void_IEnumerable_1_Claim_0;

		// Token: 0x04002B6D RID: 11117
		private static readonly IntPtr NativeMethodInfoPtr_SafeAddClaim_Private_Void_Claim_0;

		// Token: 0x04002B6E RID: 11118
		private static readonly IntPtr NativeMethodInfoPtr_FindFirst_Public_Virtual_New_Claim_String_0;

		// Token: 0x04002B6F RID: 11119
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializingMethod_Private_Void_StreamingContext_0;

		// Token: 0x04002B70 RID: 11120
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializedMethod_Private_Void_StreamingContext_0;

		// Token: 0x04002B71 RID: 11121
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializingMethod_Private_Void_StreamingContext_0;

		// Token: 0x04002B72 RID: 11122
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002B73 RID: 11123
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeClaims_Private_Void_String_0;

		// Token: 0x04002B74 RID: 11124
		private static readonly IntPtr NativeMethodInfoPtr_SerializeClaims_Private_String_0;

		// Token: 0x04002B75 RID: 11125
		private static readonly IntPtr NativeMethodInfoPtr_IsCircular_Private_Boolean_ClaimsIdentity_0;

		// Token: 0x04002B76 RID: 11126
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Private_Void_SerializationInfo_StreamingContext_Boolean_0;

		// Token: 0x020003F3 RID: 1011
		[ObfuscatedName("System.Security.Claims.ClaimsIdentity/<get_Claims>d__51")]
		public sealed class _get_Claims_d__51 : Object
		{
			// Token: 0x0600319E RID: 12702 RVA: 0x00116C60 File Offset: 0x00114E60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_Claims_d__51(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600319F RID: 12703 RVA: 0x00116CC0 File Offset: 0x00114EC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316715, XrefRangeEnd = 1316722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060031A0 RID: 12704 RVA: 0x00116D04 File Offset: 0x00114F04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316722, XrefRangeEnd = 1316757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060031A1 RID: 12705 RVA: 0x00116D54 File Offset: 0x00114F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316757, XrefRangeEnd = 1316760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000AA8 RID: 2728
			// (get) Token: 0x060031A2 RID: 12706 RVA: 0x00116D98 File Offset: 0x00114F98
			public unsafe Claim System.Collections.Generic.IEnumerator<System.Security.Claims.Claim>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Security_Claims_Claim__get_Current_Private_Virtual_Final_New_get_Claim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Claim>(intPtr3) : null;
				}
			}

			// Token: 0x060031A3 RID: 12707 RVA: 0x00116DF0 File Offset: 0x00114FF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316760, XrefRangeEnd = 1316766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000AA9 RID: 2729
			// (get) Token: 0x060031A4 RID: 12708 RVA: 0x00116E34 File Offset: 0x00115034
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060031A5 RID: 12709 RVA: 0x00116E8C File Offset: 0x0011508C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316766, XrefRangeEnd = 1316768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Claim> System_Collections_Generic_IEnumerable_System_Security_Claims_Claim__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Security_Claims_Claim__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Claim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Claim>>(intPtr3) : null;
			}

			// Token: 0x060031A6 RID: 12710 RVA: 0x00116EE4 File Offset: 0x001150E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060031A7 RID: 12711 RVA: 0x00116F3C File Offset: 0x0011513C
			// Note: this type is marked as 'beforefieldinit'.
			static _get_Claims_d__51()
			{
				Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ClaimsIdentity>.NativeClassPtr, "<get_Claims>d__51");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr);
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<>1__state");
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Claim_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<>2__current");
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<>l__initialThreadId");
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Public_ClaimsIdentity_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<>4__this");
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<i>5__2");
				ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, "<>7__wrap2");
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670286);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670287);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670288);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670289);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Security_Claims_Claim__get_Current_Private_Virtual_Final_New_get_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670290);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670291);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670292);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Security_Claims_Claim__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Claim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670293);
				ClaimsIdentity._get_Claims_d__51.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClaimsIdentity._get_Claims_d__51>.NativeClassPtr, 100670294);
			}

			// Token: 0x060031A8 RID: 12712 RVA: 0x0000215C File Offset: 0x0000035C
			public _get_Claims_d__51(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000AA2 RID: 2722
			// (get) Token: 0x060031A9 RID: 12713 RVA: 0x00117094 File Offset: 0x00115294
			// (set) Token: 0x060031AA RID: 12714 RVA: 0x001170BC File Offset: 0x001152BC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x060031AB RID: 12715 RVA: 0x001170E0 File Offset: 0x001152E0
			// (set) Token: 0x060031AC RID: 12716 RVA: 0x00117114 File Offset: 0x00115314
			public unsafe Claim field_Private_Claim_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Claim_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Claim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Claim_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x060031AD RID: 12717 RVA: 0x0011713C File Offset: 0x0011533C
			// (set) Token: 0x060031AE RID: 12718 RVA: 0x00117164 File Offset: 0x00115364
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000AA5 RID: 2725
			// (get) Token: 0x060031AF RID: 12719 RVA: 0x00117188 File Offset: 0x00115388
			// (set) Token: 0x060031B0 RID: 12720 RVA: 0x001171BC File Offset: 0x001153BC
			public unsafe ClaimsIdentity field_Public_ClaimsIdentity_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Public_ClaimsIdentity_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClaimsIdentity>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr_field_Public_ClaimsIdentity_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000AA6 RID: 2726
			// (get) Token: 0x060031B1 RID: 12721 RVA: 0x001171E4 File Offset: 0x001153E4
			// (set) Token: 0x060031B2 RID: 12722 RVA: 0x0011720C File Offset: 0x0011540C
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x17000AA7 RID: 2727
			// (get) Token: 0x060031B3 RID: 12723 RVA: 0x00117230 File Offset: 0x00115430
			// (set) Token: 0x060031B4 RID: 12724 RVA: 0x00117264 File Offset: 0x00115464
			public unsafe IEnumerator<Claim> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<Claim>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClaimsIdentity._get_Claims_d__51.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002B77 RID: 11127
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04002B78 RID: 11128
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Claim_0;

			// Token: 0x04002B79 RID: 11129
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04002B7A RID: 11130
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ClaimsIdentity_0;

			// Token: 0x04002B7B RID: 11131
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x04002B7C RID: 11132
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04002B7D RID: 11133
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002B7E RID: 11134
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002B7F RID: 11135
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04002B80 RID: 11136
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04002B81 RID: 11137
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Security_Claims_Claim__get_Current_Private_Virtual_Final_New_get_Claim_0;

			// Token: 0x04002B82 RID: 11138
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002B83 RID: 11139
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04002B84 RID: 11140
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Security_Claims_Claim__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Claim_0;

			// Token: 0x04002B85 RID: 11141
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
