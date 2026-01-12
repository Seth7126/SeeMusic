using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000BB RID: 187
	public class DefaultContractResolver : Object
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x0002DDE0 File Offset: 0x0002BFE0
		public unsafe static IContractResolver Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887852, XrefRangeEnd = 887856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IContractResolver_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0002DE28 File Offset: 0x0002C028
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x0002DE78 File Offset: 0x0002C078
		public unsafe BindingFlags DefaultMembersSearchFlags
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_DefaultMembersSearchFlags_Public_get_BindingFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_set_DefaultMembersSearchFlags_Public_set_Void_BindingFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0002DECC File Offset: 0x0002C0CC
		public unsafe bool SerializeCompilerGeneratedMembers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_SerializeCompilerGeneratedMembers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x0002DF1C File Offset: 0x0002C11C
		public unsafe bool IgnoreSerializableInterface
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreSerializableInterface_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x0002DF6C File Offset: 0x0002C16C
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0002DFBC File Offset: 0x0002C1BC
		public unsafe bool IgnoreSerializableAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreSerializableAttribute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_set_IgnoreSerializableAttribute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0002E010 File Offset: 0x0002C210
		public unsafe bool IgnoreIsSpecifiedMembers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreIsSpecifiedMembers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0002E060 File Offset: 0x0002C260
		public unsafe bool IgnoreShouldSerializeMembers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreShouldSerializeMembers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0002E0B0 File Offset: 0x0002C2B0
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x0002E108 File Offset: 0x0002C308
		public unsafe NamingStrategy NamingStrategy
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_get_NamingStrategy_Public_get_NamingStrategy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_set_NamingStrategy_Public_set_Void_NamingStrategy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0002E164 File Offset: 0x0002C364
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 887874, RefRangeEnd = 887881, XrefRangeStart = 887856, XrefRangeEnd = 887874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultContractResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887881, XrefRangeEnd = 887893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonContract ResolveContract(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_ResolveContract_Public_Virtual_New_JsonContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0002E228 File Offset: 0x0002C428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887893, XrefRangeEnd = 887903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FilterMembers(MemberInfo member)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_FilterMembers_Private_Static_Boolean_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0002E280 File Offset: 0x0002C480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887903, XrefRangeEnd = 888056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<MemberInfo> GetSerializableMembers(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_GetSerializableMembers_Protected_Virtual_New_List_1_MemberInfo_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MemberInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0002E2F8 File Offset: 0x0002C4F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888056, XrefRangeEnd = 888061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldSerializeEntityMember(MemberInfo memberInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_ShouldSerializeEntityMember_Private_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0002E360 File Offset: 0x0002C560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888061, XrefRangeEnd = 888139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonObjectContract CreateObjectContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateObjectContract_Protected_Virtual_New_JsonObjectContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonObjectContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888139, XrefRangeEnd = 888290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowUnableToSerializeError(Object o, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_ThrowUnableToSerializeError_Private_Static_Void_Object_StreamingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0002E440 File Offset: 0x0002C640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 888327, RefRangeEnd = 888328, XrefRangeStart = 888290, XrefRangeEnd = 888327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberInfo GetExtensionDataMemberForType(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetExtensionDataMemberForType_Private_MemberInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 888464, RefRangeEnd = 888465, XrefRangeStart = 888328, XrefRangeEnd = 888464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExtensionDataDelegates(JsonObjectContract contract, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_SetExtensionDataDelegates_Private_Static_Void_JsonObjectContract_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0002E514 File Offset: 0x0002C714
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 888499, RefRangeEnd = 888502, XrefRangeStart = 888465, XrefRangeEnd = 888499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstructorInfo GetAttributeConstructor(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetAttributeConstructor_Private_ConstructorInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0002E584 File Offset: 0x0002C784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 888520, RefRangeEnd = 888521, XrefRangeStart = 888502, XrefRangeEnd = 888520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstructorInfo GetImmutableConstructor(Type objectType, JsonPropertyCollection memberProperties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberProperties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetImmutableConstructor_Private_ConstructorInfo_Type_JsonPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0002E60C File Offset: 0x0002C80C
		[CallerCount(0)]
		public unsafe ConstructorInfo GetParameterizedConstructor(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetParameterizedConstructor_Private_ConstructorInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0002E67C File Offset: 0x0002C87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888521, XrefRangeEnd = 888532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IList<JsonProperty> CreateConstructorParameters(ConstructorInfo constructor, JsonPropertyCollection memberProperties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberProperties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateConstructorParameters_Protected_Virtual_New_IList_1_JsonProperty_ConstructorInfo_JsonPropertyCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<JsonProperty>>(intPtr3) : null;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0002E70C File Offset: 0x0002C90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888532, XrefRangeEnd = 888537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonProperty MatchProperty(JsonPropertyCollection properties, string name, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(properties);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_MatchProperty_Private_JsonProperty_JsonPropertyCollection_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0002E7AC File Offset: 0x0002C9AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888537, XrefRangeEnd = 888561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonProperty CreatePropertyFromConstructorParameter(JsonProperty matchingMemberProperty, ParameterInfo parameterInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(matchingMemberProperty);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameterInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreatePropertyFromConstructorParameter_Protected_Virtual_New_JsonProperty_JsonProperty_ParameterInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0002E83C File Offset: 0x0002CA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888561, XrefRangeEnd = 888565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonConverter ResolveContractConverter(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_ResolveContractConverter_Protected_Virtual_New_JsonConverter_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888565, XrefRangeEnd = 888572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Func<Object> GetDefaultCreator(Type createdType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(createdType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetDefaultCreator_Private_Func_1_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0002E924 File Offset: 0x0002CB24
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 888635, RefRangeEnd = 888643, XrefRangeStart = 888572, XrefRangeEnd = 888635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeContract(JsonContract contract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_InitializeContract_Private_Void_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x0002E980 File Offset: 0x0002CB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888643, XrefRangeEnd = 888661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResolveCallbackMethods(JsonContract contract, Type t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_ResolveCallbackMethods_Private_Void_JsonContract_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 888799, RefRangeEnd = 888801, XrefRangeStart = 888661, XrefRangeEnd = 888799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetCallbackMethodsForType(Type type, out List<SerializationCallback> onSerializing, out List<SerializationCallback> onSerialized, out List<SerializationCallback> onDeserializing, out List<SerializationCallback> onDeserialized, out List<SerializationErrorCallback> onError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr5 = 0;
			ptr6 = &intPtr5;
			IntPtr intPtr7;
			IntPtr intPtr6 = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetCallbackMethodsForType_Private_Void_Type_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationErrorCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr7);
			Il2CppException.RaiseExceptionIfNecessary(intPtr7);
			IntPtr intPtr8 = intPtr;
			onSerializing = ((intPtr8 == 0) ? null : new List(intPtr8));
			IntPtr intPtr9 = intPtr2;
			onSerialized = ((intPtr9 == 0) ? null : new List(intPtr9));
			IntPtr intPtr10 = intPtr3;
			onDeserializing = ((intPtr10 == 0) ? null : new List(intPtr10));
			IntPtr intPtr11 = intPtr4;
			onDeserialized = ((intPtr11 == 0) ? null : new List(intPtr11));
			IntPtr intPtr12 = intPtr5;
			onError = ((intPtr12 == 0) ? null : new List(intPtr12));
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0002EB38 File Offset: 0x0002CD38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 888816, RefRangeEnd = 888820, XrefRangeStart = 888801, XrefRangeEnd = 888816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConcurrentOrObservableCollection(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_IsConcurrentOrObservableCollection_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x0002EB90 File Offset: 0x0002CD90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888820, XrefRangeEnd = 888830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldSkipDeserialized(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_ShouldSkipDeserialized_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888830, XrefRangeEnd = 888840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldSkipSerializing(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_ShouldSkipSerializing_Private_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0002EC40 File Offset: 0x0002CE40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 888863, RefRangeEnd = 888865, XrefRangeStart = 888840, XrefRangeEnd = 888863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Type> GetClassHierarchyForType(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetClassHierarchyForType_Private_List_1_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0002ECB0 File Offset: 0x0002CEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888865, XrefRangeEnd = 888940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonDictionaryContract CreateDictionaryContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateDictionaryContract_Protected_Virtual_New_JsonDictionaryContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonDictionaryContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0002ED28 File Offset: 0x0002CF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888940, XrefRangeEnd = 888975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonArrayContract CreateArrayContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateArrayContract_Protected_Virtual_New_JsonArrayContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonArrayContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0002EDA0 File Offset: 0x0002CFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888975, XrefRangeEnd = 888980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonPrimitiveContract CreatePrimitiveContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreatePrimitiveContract_Protected_Virtual_New_JsonPrimitiveContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonPrimitiveContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002EE18 File Offset: 0x0002D018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888980, XrefRangeEnd = 888985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonLinqContract CreateLinqContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateLinqContract_Protected_Virtual_New_JsonLinqContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonLinqContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002EE90 File Offset: 0x0002D090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 888985, XrefRangeEnd = 889016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonISerializableContract CreateISerializableContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateISerializableContract_Protected_Virtual_New_JsonISerializableContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonISerializableContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0002EF08 File Offset: 0x0002D108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889016, XrefRangeEnd = 889053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonDynamicContract CreateDynamicContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateDynamicContract_Protected_Virtual_New_JsonDynamicContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonDynamicContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0002EF80 File Offset: 0x0002D180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889053, XrefRangeEnd = 889058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonStringContract CreateStringContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateStringContract_Protected_Virtual_New_JsonStringContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonStringContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0002EFF8 File Offset: 0x0002D1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889058, XrefRangeEnd = 889168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonContract CreateContract(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateContract_Protected_Virtual_New_JsonContract_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0002F070 File Offset: 0x0002D270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889168, XrefRangeEnd = 889175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsJsonPrimitiveType(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_IsJsonPrimitiveType_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889175, XrefRangeEnd = 889191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIConvertible(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_IsIConvertible_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002F120 File Offset: 0x0002D320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889191, XrefRangeEnd = 889206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanConvertToString(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_CanConvertToString_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0002F178 File Offset: 0x0002D378
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 889243, RefRangeEnd = 889248, XrefRangeStart = 889206, XrefRangeEnd = 889243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidCallback(MethodInfo method, Il2CppReferenceArray<ParameterInfo> parameters, Type attributeType, MethodInfo currentCallback, ref Type prevAttributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentCallback);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(prevAttributeType);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_IsValidCallback_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Type_MethodInfo_byref_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			prevAttributeType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002F250 File Offset: 0x0002D450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889248, XrefRangeEnd = 889255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClrTypeFullName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0002F2A4 File Offset: 0x0002D4A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889255, XrefRangeEnd = 889301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memberSerialization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateProperties_Protected_Virtual_New_IList_1_JsonProperty_Type_MemberSerialization_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<JsonProperty>>(intPtr3) : null;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0002F330 File Offset: 0x0002D530
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DefaultJsonNameTable GetNameTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_GetNameTable_Internal_Virtual_New_DefaultJsonNameTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultJsonNameTable>(intPtr3) : null;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0002F394 File Offset: 0x0002D594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889301, XrefRangeEnd = 889305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IValueProvider CreateMemberValueProvider(MemberInfo member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateMemberValueProvider_Protected_Virtual_New_IValueProvider_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IValueProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0002F40C File Offset: 0x0002D60C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 889330, RefRangeEnd = 889331, XrefRangeStart = 889305, XrefRangeEnd = 889330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memberSerialization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_New_JsonProperty_MemberInfo_MemberSerialization_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0002F498 File Offset: 0x0002D698
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 889430, RefRangeEnd = 889432, XrefRangeStart = 889331, XrefRangeEnd = 889430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPropertySettingsFromAttributes(JsonProperty property, Object attributeProvider, string name, Type declaringType, MemberSerialization memberSerialization, out bool allowNonPublicAccess)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(declaringType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memberSerialization;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &allowNonPublicAccess;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_SetPropertySettingsFromAttributes_Private_Void_JsonProperty_Object_String_Type_MemberSerialization_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x0002F560 File Offset: 0x0002D760
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 889466, RefRangeEnd = 889467, XrefRangeStart = 889432, XrefRangeEnd = 889466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Predicate<Object> CreateShouldSerializeTest(MemberInfo member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_CreateShouldSerializeTest_Private_Predicate_1_Object_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 889515, RefRangeEnd = 889516, XrefRangeStart = 889467, XrefRangeEnd = 889515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIsSpecifiedActions(JsonProperty property, MemberInfo member, bool allowNonPublicAccess)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowNonPublicAccess;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_SetIsSpecifiedActions_Private_Void_JsonProperty_MemberInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0002F654 File Offset: 0x0002D854
		[CallerCount(0)]
		public unsafe virtual string ResolvePropertyName(string propertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002F6C4 File Offset: 0x0002D8C4
		[CallerCount(0)]
		public unsafe virtual string ResolveExtensionDataName(string extensionDataName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(extensionDataName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_ResolveExtensionDataName_Protected_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002F734 File Offset: 0x0002D934
		[CallerCount(0)]
		public unsafe virtual string ResolveDictionaryKey(string dictionaryKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dictionaryKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultContractResolver.NativeMethodInfoPtr_ResolveDictionaryKey_Protected_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0002F7A4 File Offset: 0x0002D9A4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 889516, RefRangeEnd = 889528, XrefRangeStart = 889516, XrefRangeEnd = 889516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetResolvedPropertyName(string propertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.NativeMethodInfoPtr_GetResolvedPropertyName_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0002F808 File Offset: 0x0002DA08
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultContractResolver()
		{
			Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "DefaultContractResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr);
			DefaultContractResolver.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "_instance");
			DefaultContractResolver.NativeFieldInfoPtr_BlacklistedTypeNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "BlacklistedTypeNames");
			DefaultContractResolver.NativeFieldInfoPtr_BuiltInConverters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "BuiltInConverters");
			DefaultContractResolver.NativeFieldInfoPtr__nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "_nameTable");
			DefaultContractResolver.NativeFieldInfoPtr__contractCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "_contractCache");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_BindingFlags_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<DefaultMembersSearchFlags>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<SerializeCompilerGeneratedMembers>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<IgnoreSerializableInterface>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<IgnoreSerializableAttribute>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<IgnoreIsSpecifiedMembers>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<IgnoreShouldSerializeMembers>k__BackingField");
			DefaultContractResolver.NativeFieldInfoPtr_field_Private_NamingStrategy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<NamingStrategy>k__BackingField");
			DefaultContractResolver.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664340);
			DefaultContractResolver.NativeMethodInfoPtr_get_DefaultMembersSearchFlags_Public_get_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664341);
			DefaultContractResolver.NativeMethodInfoPtr_set_DefaultMembersSearchFlags_Public_set_Void_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664342);
			DefaultContractResolver.NativeMethodInfoPtr_get_SerializeCompilerGeneratedMembers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664343);
			DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreSerializableInterface_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664344);
			DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreSerializableAttribute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664345);
			DefaultContractResolver.NativeMethodInfoPtr_set_IgnoreSerializableAttribute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664346);
			DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreIsSpecifiedMembers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664347);
			DefaultContractResolver.NativeMethodInfoPtr_get_IgnoreShouldSerializeMembers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664348);
			DefaultContractResolver.NativeMethodInfoPtr_get_NamingStrategy_Public_get_NamingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664349);
			DefaultContractResolver.NativeMethodInfoPtr_set_NamingStrategy_Public_set_Void_NamingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664350);
			DefaultContractResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664351);
			DefaultContractResolver.NativeMethodInfoPtr_ResolveContract_Public_Virtual_New_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664352);
			DefaultContractResolver.NativeMethodInfoPtr_FilterMembers_Private_Static_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664353);
			DefaultContractResolver.NativeMethodInfoPtr_GetSerializableMembers_Protected_Virtual_New_List_1_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664354);
			DefaultContractResolver.NativeMethodInfoPtr_ShouldSerializeEntityMember_Private_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664355);
			DefaultContractResolver.NativeMethodInfoPtr_CreateObjectContract_Protected_Virtual_New_JsonObjectContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664356);
			DefaultContractResolver.NativeMethodInfoPtr_ThrowUnableToSerializeError_Private_Static_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664357);
			DefaultContractResolver.NativeMethodInfoPtr_GetExtensionDataMemberForType_Private_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664358);
			DefaultContractResolver.NativeMethodInfoPtr_SetExtensionDataDelegates_Private_Static_Void_JsonObjectContract_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664359);
			DefaultContractResolver.NativeMethodInfoPtr_GetAttributeConstructor_Private_ConstructorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664360);
			DefaultContractResolver.NativeMethodInfoPtr_GetImmutableConstructor_Private_ConstructorInfo_Type_JsonPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664361);
			DefaultContractResolver.NativeMethodInfoPtr_GetParameterizedConstructor_Private_ConstructorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664362);
			DefaultContractResolver.NativeMethodInfoPtr_CreateConstructorParameters_Protected_Virtual_New_IList_1_JsonProperty_ConstructorInfo_JsonPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664363);
			DefaultContractResolver.NativeMethodInfoPtr_MatchProperty_Private_JsonProperty_JsonPropertyCollection_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664364);
			DefaultContractResolver.NativeMethodInfoPtr_CreatePropertyFromConstructorParameter_Protected_Virtual_New_JsonProperty_JsonProperty_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664365);
			DefaultContractResolver.NativeMethodInfoPtr_ResolveContractConverter_Protected_Virtual_New_JsonConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664366);
			DefaultContractResolver.NativeMethodInfoPtr_GetDefaultCreator_Private_Func_1_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664367);
			DefaultContractResolver.NativeMethodInfoPtr_InitializeContract_Private_Void_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664368);
			DefaultContractResolver.NativeMethodInfoPtr_ResolveCallbackMethods_Private_Void_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664369);
			DefaultContractResolver.NativeMethodInfoPtr_GetCallbackMethodsForType_Private_Void_Type_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationErrorCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664370);
			DefaultContractResolver.NativeMethodInfoPtr_IsConcurrentOrObservableCollection_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664371);
			DefaultContractResolver.NativeMethodInfoPtr_ShouldSkipDeserialized_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664372);
			DefaultContractResolver.NativeMethodInfoPtr_ShouldSkipSerializing_Private_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664373);
			DefaultContractResolver.NativeMethodInfoPtr_GetClassHierarchyForType_Private_List_1_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664374);
			DefaultContractResolver.NativeMethodInfoPtr_CreateDictionaryContract_Protected_Virtual_New_JsonDictionaryContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664375);
			DefaultContractResolver.NativeMethodInfoPtr_CreateArrayContract_Protected_Virtual_New_JsonArrayContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664376);
			DefaultContractResolver.NativeMethodInfoPtr_CreatePrimitiveContract_Protected_Virtual_New_JsonPrimitiveContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664377);
			DefaultContractResolver.NativeMethodInfoPtr_CreateLinqContract_Protected_Virtual_New_JsonLinqContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664378);
			DefaultContractResolver.NativeMethodInfoPtr_CreateISerializableContract_Protected_Virtual_New_JsonISerializableContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664379);
			DefaultContractResolver.NativeMethodInfoPtr_CreateDynamicContract_Protected_Virtual_New_JsonDynamicContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664380);
			DefaultContractResolver.NativeMethodInfoPtr_CreateStringContract_Protected_Virtual_New_JsonStringContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664381);
			DefaultContractResolver.NativeMethodInfoPtr_CreateContract_Protected_Virtual_New_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664382);
			DefaultContractResolver.NativeMethodInfoPtr_IsJsonPrimitiveType_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664383);
			DefaultContractResolver.NativeMethodInfoPtr_IsIConvertible_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664384);
			DefaultContractResolver.NativeMethodInfoPtr_CanConvertToString_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664385);
			DefaultContractResolver.NativeMethodInfoPtr_IsValidCallback_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Type_MethodInfo_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664386);
			DefaultContractResolver.NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664387);
			DefaultContractResolver.NativeMethodInfoPtr_CreateProperties_Protected_Virtual_New_IList_1_JsonProperty_Type_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664388);
			DefaultContractResolver.NativeMethodInfoPtr_GetNameTable_Internal_Virtual_New_DefaultJsonNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664389);
			DefaultContractResolver.NativeMethodInfoPtr_CreateMemberValueProvider_Protected_Virtual_New_IValueProvider_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664390);
			DefaultContractResolver.NativeMethodInfoPtr_CreateProperty_Protected_Virtual_New_JsonProperty_MemberInfo_MemberSerialization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664391);
			DefaultContractResolver.NativeMethodInfoPtr_SetPropertySettingsFromAttributes_Private_Void_JsonProperty_Object_String_Type_MemberSerialization_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664392);
			DefaultContractResolver.NativeMethodInfoPtr_CreateShouldSerializeTest_Private_Predicate_1_Object_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664393);
			DefaultContractResolver.NativeMethodInfoPtr_SetIsSpecifiedActions_Private_Void_JsonProperty_MemberInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664394);
			DefaultContractResolver.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664395);
			DefaultContractResolver.NativeMethodInfoPtr_ResolveExtensionDataName_Protected_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664396);
			DefaultContractResolver.NativeMethodInfoPtr_ResolveDictionaryKey_Protected_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664397);
			DefaultContractResolver.NativeMethodInfoPtr_GetResolvedPropertyName_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, 100664398);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00002B3B File Offset: 0x00000D3B
		public DefaultContractResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0002FDC4 File Offset: 0x0002DFC4
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0002FDEF File Offset: 0x0002DFEF
		public unsafe static IContractResolver _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0002FE04 File Offset: 0x0002E004
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0002FE2F File Offset: 0x0002E02F
		public unsafe static Il2CppStringArray BlacklistedTypeNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.NativeFieldInfoPtr_BlacklistedTypeNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.NativeFieldInfoPtr_BlacklistedTypeNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0002FE44 File Offset: 0x0002E044
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0002FE6F File Offset: 0x0002E06F
		public unsafe static Il2CppReferenceArray<JsonConverter> BuiltInConverters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.NativeFieldInfoPtr_BuiltInConverters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<JsonConverter>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.NativeFieldInfoPtr_BuiltInConverters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0002FE84 File Offset: 0x0002E084
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0002FEB8 File Offset: 0x0002E0B8
		public unsafe DefaultJsonNameTable _nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr__nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultJsonNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr__nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0002FEE0 File Offset: 0x0002E0E0
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0002FF14 File Offset: 0x0002E114
		public unsafe ThreadSafeStore<Type, JsonContract> _contractCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr__contractCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Type, JsonContract>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr__contractCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0002FF3C File Offset: 0x0002E13C
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0002FF64 File Offset: 0x0002E164
		public unsafe BindingFlags field_Private_BindingFlags_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_BindingFlags_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_BindingFlags_0)) = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0002FF88 File Offset: 0x0002E188
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0002FFB0 File Offset: 0x0002E1B0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x0002FFD4 File Offset: 0x0002E1D4
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00030020 File Offset: 0x0002E220
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00030048 File Offset: 0x0002E248
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0003006C File Offset: 0x0002E26C
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00030094 File Offset: 0x0002E294
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x000300B8 File Offset: 0x0002E2B8
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x000300E0 File Offset: 0x0002E2E0
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00030104 File Offset: 0x0002E304
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00030138 File Offset: 0x0002E338
		public unsafe NamingStrategy field_Private_NamingStrategy_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_NamingStrategy_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.NativeFieldInfoPtr_field_Private_NamingStrategy_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeFieldInfoPtr_BlacklistedTypeNames;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeFieldInfoPtr_BuiltInConverters;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeFieldInfoPtr__nameTable;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeFieldInfoPtr__contractCache;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BindingFlags_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NamingStrategy_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Internal_Static_get_IContractResolver_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultMembersSearchFlags_Public_get_BindingFlags_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultMembersSearchFlags_Public_set_Void_BindingFlags_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializeCompilerGeneratedMembers_Public_get_Boolean_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreSerializableInterface_Public_get_Boolean_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreSerializableAttribute_Public_get_Boolean_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_set_IgnoreSerializableAttribute_Public_set_Void_Boolean_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreIsSpecifiedMembers_Public_get_Boolean_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreShouldSerializeMembers_Public_get_Boolean_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_get_NamingStrategy_Public_get_NamingStrategy_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_set_NamingStrategy_Public_set_Void_NamingStrategy_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_ResolveContract_Public_Virtual_New_JsonContract_Type_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_FilterMembers_Private_Static_Boolean_MemberInfo_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializableMembers_Protected_Virtual_New_List_1_MemberInfo_Type_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeEntityMember_Private_Boolean_MemberInfo_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjectContract_Protected_Virtual_New_JsonObjectContract_Type_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnableToSerializeError_Private_Static_Void_Object_StreamingContext_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr_GetExtensionDataMemberForType_Private_MemberInfo_Type_0;

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeMethodInfoPtr_SetExtensionDataDelegates_Private_Static_Void_JsonObjectContract_MemberInfo_0;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeConstructor_Private_ConstructorInfo_Type_0;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeMethodInfoPtr_GetImmutableConstructor_Private_ConstructorInfo_Type_JsonPropertyCollection_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeMethodInfoPtr_GetParameterizedConstructor_Private_ConstructorInfo_Type_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeMethodInfoPtr_CreateConstructorParameters_Protected_Virtual_New_IList_1_JsonProperty_ConstructorInfo_JsonPropertyCollection_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeMethodInfoPtr_MatchProperty_Private_JsonProperty_JsonPropertyCollection_String_Type_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeMethodInfoPtr_CreatePropertyFromConstructorParameter_Protected_Virtual_New_JsonProperty_JsonProperty_ParameterInfo_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_ResolveContractConverter_Protected_Virtual_New_JsonConverter_Type_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultCreator_Private_Func_1_Object_Type_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr_InitializeContract_Private_Void_JsonContract_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_ResolveCallbackMethods_Private_Void_JsonContract_Type_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_GetCallbackMethodsForType_Private_Void_Type_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationCallback_byref_List_1_SerializationErrorCallback_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_IsConcurrentOrObservableCollection_Private_Static_Boolean_Type_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSkipDeserialized_Private_Static_Boolean_Type_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSkipSerializing_Private_Static_Boolean_Type_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_GetClassHierarchyForType_Private_List_1_Type_Type_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_CreateDictionaryContract_Protected_Virtual_New_JsonDictionaryContract_Type_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_CreateArrayContract_Protected_Virtual_New_JsonArrayContract_Type_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr_CreatePrimitiveContract_Protected_Virtual_New_JsonPrimitiveContract_Type_0;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeMethodInfoPtr_CreateLinqContract_Protected_Virtual_New_JsonLinqContract_Type_0;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_CreateISerializableContract_Protected_Virtual_New_JsonISerializableContract_Type_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_CreateDynamicContract_Protected_Virtual_New_JsonDynamicContract_Type_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_CreateStringContract_Protected_Virtual_New_JsonStringContract_Type_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_CreateContract_Protected_Virtual_New_JsonContract_Type_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_IsJsonPrimitiveType_Internal_Static_Boolean_Type_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_IsIConvertible_Internal_Static_Boolean_Type_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertToString_Internal_Static_Boolean_Type_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCallback_Private_Static_Boolean_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_Type_MethodInfo_byref_Type_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperties_Protected_Virtual_New_IList_1_JsonProperty_Type_MemberSerialization_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_GetNameTable_Internal_Virtual_New_DefaultJsonNameTable_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_CreateMemberValueProvider_Protected_Virtual_New_IValueProvider_MemberInfo_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Protected_Virtual_New_JsonProperty_MemberInfo_MemberSerialization_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertySettingsFromAttributes_Private_Void_JsonProperty_Object_String_Type_MemberSerialization_byref_Boolean_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_CreateShouldSerializeTest_Private_Predicate_1_Object_MemberInfo_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_SetIsSpecifiedActions_Private_Void_JsonProperty_MemberInfo_Boolean_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_New_String_String_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_ResolveExtensionDataName_Protected_Virtual_New_String_String_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_ResolveDictionaryKey_Protected_Virtual_New_String_String_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedPropertyName_Public_String_String_0;

		// Token: 0x020000BC RID: 188
		public class EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue> : Object
		{
			// Token: 0x06000889 RID: 2185 RVA: 0x00030160 File Offset: 0x0002E360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887742, XrefRangeEnd = 887747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnumerableDictionaryWrapper(IEnumerable<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_KeyValuePair_2_TEnumeratorKey_TEnumeratorValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600088A RID: 2186 RVA: 0x000301C4 File Offset: 0x0002E3C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator<KeyValuePair<Object, Object>> GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<Object, Object>>>(intPtr3) : null;
			}

			// Token: 0x0600088B RID: 2187 RVA: 0x0003021C File Offset: 0x0002E41C
			[CallerCount(0)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600088C RID: 2188 RVA: 0x00030274 File Offset: 0x0002E474
			// Note: this type is marked as 'beforefieldinit'.
			static EnumerableDictionaryWrapper()
			{
				Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "EnumerableDictionaryWrapper`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumeratorKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumeratorValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr);
				DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeFieldInfoPtr__e = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr, "_e");
				DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_KeyValuePair_2_TEnumeratorKey_TEnumeratorValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr, 100664400);
				DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr, 100664401);
				DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr, 100664402);
			}

			// Token: 0x0600088D RID: 2189 RVA: 0x00002B3B File Offset: 0x00000D3B
			public EnumerableDictionaryWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000233 RID: 563
			// (get) Token: 0x0600088E RID: 2190 RVA: 0x0003033C File Offset: 0x0002E53C
			// (set) Token: 0x0600088F RID: 2191 RVA: 0x00030370 File Offset: 0x0002E570
			public unsafe IEnumerable<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeFieldInfoPtr__e);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<KeyValuePair<TEnumeratorKey, TEnumeratorValue>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>.NativeFieldInfoPtr__e), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006B5 RID: 1717
			private static readonly IntPtr NativeFieldInfoPtr__e;

			// Token: 0x040006B6 RID: 1718
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_KeyValuePair_2_TEnumeratorKey_TEnumeratorValue_0;

			// Token: 0x040006B7 RID: 1719
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Object_Object_0;

			// Token: 0x040006B8 RID: 1720
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

			// Token: 0x020000BD RID: 189
			[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/EnumerableDictionaryWrapper`2/<GetEnumerator>d__2")]
			public sealed class _GetEnumerator_d__2 : Object
			{
				// Token: 0x06000890 RID: 2192 RVA: 0x00030398 File Offset: 0x0002E598
				[CallerCount(337)]
				[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe _GetEnumerator_d__2(int param_1)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref param_1;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000891 RID: 2193 RVA: 0x000303F8 File Offset: 0x0002E5F8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_IDisposable_Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000892 RID: 2194 RVA: 0x0003043C File Offset: 0x0002E63C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887712, XrefRangeEnd = 887730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000893 RID: 2195 RVA: 0x0003048C File Offset: 0x0002E68C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887730, XrefRangeEnd = 887733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __m__Finally1()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000238 RID: 568
				// (get) Token: 0x06000894 RID: 2196 RVA: 0x000304D0 File Offset: 0x0002E6D0
				public unsafe KeyValuePair<Object, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.Object,System.Object>>.Current
				{
					[CallerCount(0)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_Object_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return new KeyValuePair<Object, Object>(intPtr);
					}
				}

				// Token: 0x06000895 RID: 2197 RVA: 0x0003051C File Offset: 0x0002E71C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887733, XrefRangeEnd = 887739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void System_Collections_IEnumerator_Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x17000239 RID: 569
				// (get) Token: 0x06000896 RID: 2198 RVA: 0x00030560 File Offset: 0x0002E760
				public unsafe Object System.Collections.IEnumerator.Current
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887739, XrefRangeEnd = 887742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06000897 RID: 2199 RVA: 0x000305B8 File Offset: 0x0002E7B8
				// Note: this type is marked as 'beforefieldinit'.
				static _GetEnumerator_d__2()
				{
					Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>.NativeClassPtr, "<GetEnumerator>d__2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
					{
						Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumeratorKey>.NativeClassPtr)),
						Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumeratorValue>.NativeClassPtr))
					})).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, "<>1__state");
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_KeyValuePair_2_Object_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, "<>2__current");
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Public_EnumerableDictionaryWrapper_2_TEnumeratorKey_TEnumeratorValue_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, "<>4__this");
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, "<>7__wrap1");
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664403);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664404);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664405);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664406);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_Object_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664407);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664408);
					DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2>.NativeClassPtr, 100664409);
				}

				// Token: 0x06000898 RID: 2200 RVA: 0x00002B3B File Offset: 0x00000D3B
				public _GetEnumerator_d__2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000234 RID: 564
				// (get) Token: 0x06000899 RID: 2201 RVA: 0x0003070C File Offset: 0x0002E90C
				// (set) Token: 0x0600089A RID: 2202 RVA: 0x00030734 File Offset: 0x0002E934
				public unsafe int field_Private_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
					}
				}

				// Token: 0x17000235 RID: 565
				// (get) Token: 0x0600089B RID: 2203 RVA: 0x00030758 File Offset: 0x0002E958
				// (set) Token: 0x0600089C RID: 2204 RVA: 0x0003078A File Offset: 0x0002E98A
				public KeyValuePair<Object, Object> field_Private_KeyValuePair_2_Object_Object_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_KeyValuePair_2_Object_Object_0);
						return new KeyValuePair<Object, Object>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<Object, Object>>.NativeClassPtr, intPtr));
					}
					set
					{
						cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Private_KeyValuePair_2_Object_Object_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<Object, Object>>.NativeClassPtr, (UIntPtr)0));
					}
				}

				// Token: 0x17000236 RID: 566
				// (get) Token: 0x0600089D RID: 2205 RVA: 0x000307C0 File Offset: 0x0002E9C0
				// (set) Token: 0x0600089E RID: 2206 RVA: 0x000307F4 File Offset: 0x0002E9F4
				public unsafe DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue> field_Public_EnumerableDictionaryWrapper_2_TEnumeratorKey_TEnumeratorValue_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Public_EnumerableDictionaryWrapper_2_TEnumeratorKey_TEnumeratorValue_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr_field_Public_EnumerableDictionaryWrapper_2_TEnumeratorKey_TEnumeratorValue_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000237 RID: 567
				// (get) Token: 0x0600089F RID: 2207 RVA: 0x0003081C File Offset: 0x0002EA1C
				// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00030850 File Offset: 0x0002EA50
				public unsafe IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> __7__wrap1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr___7__wrap1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue>._GetEnumerator_d__2.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040006B9 RID: 1721
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

				// Token: 0x040006BA RID: 1722
				private static readonly IntPtr NativeFieldInfoPtr_field_Private_KeyValuePair_2_Object_Object_0;

				// Token: 0x040006BB RID: 1723
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_EnumerableDictionaryWrapper_2_TEnumeratorKey_TEnumeratorValue_0;

				// Token: 0x040006BC RID: 1724
				private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

				// Token: 0x040006BD RID: 1725
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

				// Token: 0x040006BE RID: 1726
				private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

				// Token: 0x040006BF RID: 1727
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

				// Token: 0x040006C0 RID: 1728
				private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

				// Token: 0x040006C1 RID: 1729
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Collections_Generic_KeyValuePair_System_Object_System_Object___get_Current_Private_Virtual_Final_New_get_KeyValuePair_2_Object_Object_0;

				// Token: 0x040006C2 RID: 1730
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

				// Token: 0x040006C3 RID: 1731
				private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
			}
		}

		// Token: 0x020000BE RID: 190
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique : Object
		{
			// Token: 0x060008A1 RID: 2209 RVA: 0x00030878 File Offset: 0x0002EA78
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008A2 RID: 2210 RVA: 0x000308C4 File Offset: 0x0002EAC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887747, XrefRangeEnd = 887753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSerializableMembers_b__40_0(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetSerializableMembers_b__40_0_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008A3 RID: 2211 RVA: 0x0003092C File Offset: 0x0002EB2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887753, XrefRangeEnd = 887756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSerializableMembers_b__40_1(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetSerializableMembers_b__40_1_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008A4 RID: 2212 RVA: 0x00030994 File Offset: 0x0002EB94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887756, XrefRangeEnd = 887767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<MemberInfo> _GetExtensionDataMemberForType_b__44_0(Type baseType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseType);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_0_Internal_IEnumerable_1_MemberInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<MemberInfo>>(intPtr3) : null;
				}
			}

			// Token: 0x060008A5 RID: 2213 RVA: 0x00030A04 File Offset: 0x0002EC04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887767, XrefRangeEnd = 887797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetExtensionDataMemberForType_b__44_1(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_1_Internal_Boolean_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008A6 RID: 2214 RVA: 0x00030A6C File Offset: 0x0002EC6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887797, XrefRangeEnd = 887804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetAttributeConstructor_b__47_0(ConstructorInfo c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetAttributeConstructor_b__47_0_Internal_Boolean_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008A7 RID: 2215 RVA: 0x00030AD4 File Offset: 0x0002ECD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887804, XrefRangeEnd = 887806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _CreateProperties_b__75_0(JsonProperty p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__CreateProperties_b__75_0_Internal_Int32_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008A8 RID: 2216 RVA: 0x00030B3C File Offset: 0x0002ED3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__40_0");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__40_1");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__44_0");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__44_1");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__47_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__47_0");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__75_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, "<>9__75_0");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664411);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetSerializableMembers_b__40_0_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664412);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetSerializableMembers_b__40_1_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664413);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_0_Internal_IEnumerable_1_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664414);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_1_Internal_Boolean_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664415);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__GetAttributeConstructor_b__47_0_Internal_Boolean_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664416);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeMethodInfoPtr__CreateProperties_b__75_0_Internal_Int32_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>.NativeClassPtr, 100664417);
			}

			// Token: 0x060008A9 RID: 2217 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700023A RID: 570
			// (get) Token: 0x060008AA RID: 2218 RVA: 0x00030C80 File Offset: 0x0002EE80
			// (set) Token: 0x060008AB RID: 2219 RVA: 0x00030CAB File Offset: 0x0002EEAB
			public unsafe static DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023B RID: 571
			// (get) Token: 0x060008AC RID: 2220 RVA: 0x00030CC0 File Offset: 0x0002EEC0
			// (set) Token: 0x060008AD RID: 2221 RVA: 0x00030CEB File Offset: 0x0002EEEB
			public unsafe static Func<MemberInfo, bool> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023C RID: 572
			// (get) Token: 0x060008AE RID: 2222 RVA: 0x00030D00 File Offset: 0x0002EF00
			// (set) Token: 0x060008AF RID: 2223 RVA: 0x00030D2B File Offset: 0x0002EF2B
			public unsafe static Func<MemberInfo, bool> __9__40_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__40_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023D RID: 573
			// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00030D40 File Offset: 0x0002EF40
			// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00030D6B File Offset: 0x0002EF6B
			public unsafe static Func<Type, IEnumerable<MemberInfo>> __9__44_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, IEnumerable<MemberInfo>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023E RID: 574
			// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00030D80 File Offset: 0x0002EF80
			// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00030DAB File Offset: 0x0002EFAB
			public unsafe static Func<MemberInfo, bool> __9__44_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__44_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700023F RID: 575
			// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00030DC0 File Offset: 0x0002EFC0
			// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00030DEB File Offset: 0x0002EFEB
			public unsafe static Func<ConstructorInfo, bool> __9__47_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__47_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ConstructorInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__47_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000240 RID: 576
			// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00030E00 File Offset: 0x0002F000
			// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00030E2B File Offset: 0x0002F02B
			public unsafe static Func<JsonProperty, int> __9__75_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__75_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedObFu2MeBoTyFu2MeBoUnique.NativeFieldInfoPtr___9__75_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006C4 RID: 1732
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040006C5 RID: 1733
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x040006C6 RID: 1734
			private static readonly IntPtr NativeFieldInfoPtr___9__40_1;

			// Token: 0x040006C7 RID: 1735
			private static readonly IntPtr NativeFieldInfoPtr___9__44_0;

			// Token: 0x040006C8 RID: 1736
			private static readonly IntPtr NativeFieldInfoPtr___9__44_1;

			// Token: 0x040006C9 RID: 1737
			private static readonly IntPtr NativeFieldInfoPtr___9__47_0;

			// Token: 0x040006CA RID: 1738
			private static readonly IntPtr NativeFieldInfoPtr___9__75_0;

			// Token: 0x040006CB RID: 1739
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006CC RID: 1740
			private static readonly IntPtr NativeMethodInfoPtr__GetSerializableMembers_b__40_0_Internal_Boolean_MemberInfo_0;

			// Token: 0x040006CD RID: 1741
			private static readonly IntPtr NativeMethodInfoPtr__GetSerializableMembers_b__40_1_Internal_Boolean_MemberInfo_0;

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_0_Internal_IEnumerable_1_MemberInfo_Type_0;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeMethodInfoPtr__GetExtensionDataMemberForType_b__44_1_Internal_Boolean_MemberInfo_0;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeMethodInfoPtr__GetAttributeConstructor_b__47_0_Internal_Boolean_ConstructorInfo_0;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeMethodInfoPtr__CreateProperties_b__75_0_Internal_Int32_JsonProperty_0;
		}

		// Token: 0x020000BF RID: 191
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass42_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0 : Object
		{
			// Token: 0x060008B8 RID: 2232 RVA: 0x00030E40 File Offset: 0x0002F040
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B9 RID: 2233 RVA: 0x00030E8C File Offset: 0x0002F08C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887806, XrefRangeEnd = 887807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CreateObjectContract_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeMethodInfoPtr__CreateObjectContract_b__0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008BA RID: 2234 RVA: 0x00030EF0 File Offset: 0x0002F0F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeFieldInfoPtr_namingStrategy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr, "namingStrategy");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr, 100664418);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeMethodInfoPtr__CreateObjectContract_b__0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0>.NativeClassPtr, 100664419);
			}

			// Token: 0x060008BB RID: 2235 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000241 RID: 577
			// (get) Token: 0x060008BC RID: 2236 RVA: 0x00030F58 File Offset: 0x0002F158
			// (set) Token: 0x060008BD RID: 2237 RVA: 0x00030F8C File Offset: 0x0002F18C
			public unsafe NamingStrategy namingStrategy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeFieldInfoPtr_namingStrategy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt0.NativeFieldInfoPtr_namingStrategy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeFieldInfoPtr_namingStrategy;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr__CreateObjectContract_b__0_Internal_String_String_0;
		}

		// Token: 0x020000C0 RID: 192
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass45_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique : Object
		{
			// Token: 0x060008BE RID: 2238 RVA: 0x00030FB4 File Offset: 0x0002F1B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008BF RID: 2239 RVA: 0x00031000 File Offset: 0x0002F200
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass45_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_getExtensionDataDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr, "getExtensionDataDictionary");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_member = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr, "member");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>.NativeClassPtr, 100664420);
			}

			// Token: 0x060008C0 RID: 2240 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000242 RID: 578
			// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00031068 File Offset: 0x0002F268
			// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0003109C File Offset: 0x0002F29C
			public unsafe Func<Object, Object> getExtensionDataDictionary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_getExtensionDataDictionary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_getExtensionDataDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000243 RID: 579
			// (get) Token: 0x060008C3 RID: 2243 RVA: 0x000310C4 File Offset: 0x0002F2C4
			// (set) Token: 0x060008C4 RID: 2244 RVA: 0x000310F8 File Offset: 0x0002F2F8
			public unsafe MemberInfo member
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_member);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique.NativeFieldInfoPtr_member), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeFieldInfoPtr_getExtensionDataDictionary;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeFieldInfoPtr_member;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000C1 RID: 193
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass45_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique : Object
		{
			// Token: 0x060008C5 RID: 2245 RVA: 0x00031120 File Offset: 0x0002F320
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x0003116C File Offset: 0x0002F36C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887807, XrefRangeEnd = 887834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetExtensionDataDelegates_b__0(Object o, string key, Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeMethodInfoPtr__SetExtensionDataDelegates_b__0_Internal_Void_Object_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008C7 RID: 2247 RVA: 0x000311F8 File Offset: 0x0002F3F8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass45_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, "setExtensionDataDictionary");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_createExtensionDataDictionary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, "createExtensionDataDictionary");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionaryValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, "setExtensionDataDictionaryValue");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, "CS$<>8__locals1");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, 100664421);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeMethodInfoPtr__SetExtensionDataDelegates_b__0_Internal_Void_Object_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique>.NativeClassPtr, 100664422);
			}

			// Token: 0x060008C8 RID: 2248 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000244 RID: 580
			// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0003129C File Offset: 0x0002F49C
			// (set) Token: 0x060008CA RID: 2250 RVA: 0x000312D0 File Offset: 0x0002F4D0
			public unsafe Action<Object, Object> setExtensionDataDictionary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000245 RID: 581
			// (get) Token: 0x060008CB RID: 2251 RVA: 0x000312F8 File Offset: 0x0002F4F8
			// (set) Token: 0x060008CC RID: 2252 RVA: 0x0003132C File Offset: 0x0002F52C
			public unsafe Func<Object> createExtensionDataDictionary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_createExtensionDataDictionary);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_createExtensionDataDictionary), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000246 RID: 582
			// (get) Token: 0x060008CD RID: 2253 RVA: 0x00031354 File Offset: 0x0002F554
			// (set) Token: 0x060008CE RID: 2254 RVA: 0x00031388 File Offset: 0x0002F588
			public unsafe MethodCall<Object, Object> setExtensionDataDictionaryValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionaryValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_setExtensionDataDictionaryValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000247 RID: 583
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x000313B0 File Offset: 0x0002F5B0
			// (set) Token: 0x060008D0 RID: 2256 RVA: 0x000313E4 File Offset: 0x0002F5E4
			public unsafe DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedAc2ObseObFu1crMeObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeFieldInfoPtr_setExtensionDataDictionary;

			// Token: 0x040006D9 RID: 1753
			private static readonly IntPtr NativeFieldInfoPtr_createExtensionDataDictionary;

			// Token: 0x040006DA RID: 1754
			private static readonly IntPtr NativeFieldInfoPtr_setExtensionDataDictionaryValue;

			// Token: 0x040006DB RID: 1755
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0;

			// Token: 0x040006DC RID: 1756
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006DD RID: 1757
			private static readonly IntPtr NativeMethodInfoPtr__SetExtensionDataDelegates_b__0_Internal_Void_Object_String_Object_0;
		}

		// Token: 0x020000C2 RID: 194
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass45_2")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique : Object
		{
			// Token: 0x060008D1 RID: 2257 RVA: 0x0003140C File Offset: 0x0002F60C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D2 RID: 2258 RVA: 0x00031458 File Offset: 0x0002F658
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887834, XrefRangeEnd = 887843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<KeyValuePair<Object, Object>> _SetExtensionDataDelegates_b__1(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeMethodInfoPtr__SetExtensionDataDelegates_b__1_Internal_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<KeyValuePair<Object, Object>>>(intPtr3) : null;
				}
			}

			// Token: 0x060008D3 RID: 2259 RVA: 0x000314C8 File Offset: 0x0002F6C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass45_2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_createEnumerableWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr, "createEnumerableWrapper");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr, "CS$<>8__locals2");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr, 100664423);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeMethodInfoPtr__SetExtensionDataDelegates_b__1_Internal_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique>.NativeClassPtr, 100664424);
			}

			// Token: 0x060008D4 RID: 2260 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000248 RID: 584
			// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00031544 File Offset: 0x0002F744
			// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00031578 File Offset: 0x0002F778
			public unsafe ObjectConstructor<Object> createEnumerableWrapper
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_createEnumerableWrapper);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_createEnumerableWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000249 RID: 585
			// (get) Token: 0x060008D7 RID: 2263 RVA: 0x000315A0 File Offset: 0x0002F7A0
			// (set) Token: 0x060008D8 RID: 2264 RVA: 0x000315D4 File Offset: 0x0002F7D4
			public unsafe DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedOb1crObObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006DE RID: 1758
			private static readonly IntPtr NativeFieldInfoPtr_createEnumerableWrapper;

			// Token: 0x040006DF RID: 1759
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedFu2ObgeObMemeUnique_0;

			// Token: 0x040006E0 RID: 1760
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006E1 RID: 1761
			private static readonly IntPtr NativeMethodInfoPtr__SetExtensionDataDelegates_b__1_Internal_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0;
		}

		// Token: 0x020000C3 RID: 195
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass62_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1 : Object
		{
			// Token: 0x060008D9 RID: 2265 RVA: 0x000315FC File Offset: 0x0002F7FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DA RID: 2266 RVA: 0x00031648 File Offset: 0x0002F848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CreateDictionaryContract_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeMethodInfoPtr__CreateDictionaryContract_b__0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x000316AC File Offset: 0x0002F8AC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass62_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeFieldInfoPtr_namingStrategy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr, "namingStrategy");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr, 100664425);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeMethodInfoPtr__CreateDictionaryContract_b__0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1>.NativeClassPtr, 100664426);
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x060008DD RID: 2269 RVA: 0x00031714 File Offset: 0x0002F914
			// (set) Token: 0x060008DE RID: 2270 RVA: 0x00031748 File Offset: 0x0002F948
			public unsafe NamingStrategy namingStrategy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeFieldInfoPtr_namingStrategy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt1.NativeFieldInfoPtr_namingStrategy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006E2 RID: 1762
			private static readonly IntPtr NativeFieldInfoPtr_namingStrategy;

			// Token: 0x040006E3 RID: 1763
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006E4 RID: 1764
			private static readonly IntPtr NativeMethodInfoPtr__CreateDictionaryContract_b__0_Internal_String_String_0;
		}

		// Token: 0x020000C4 RID: 196
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass67_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2 : Object
		{
			// Token: 0x060008DF RID: 2271 RVA: 0x00031770 File Offset: 0x0002F970
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E0 RID: 2272 RVA: 0x000317BC File Offset: 0x0002F9BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CreateDynamicContract_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeMethodInfoPtr__CreateDynamicContract_b__0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008E1 RID: 2273 RVA: 0x00031820 File Offset: 0x0002FA20
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass67_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeFieldInfoPtr_namingStrategy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr, "namingStrategy");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr, 100664427);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeMethodInfoPtr__CreateDynamicContract_b__0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2>.NativeClassPtr, 100664428);
			}

			// Token: 0x060008E2 RID: 2274 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700024B RID: 587
			// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00031888 File Offset: 0x0002FA88
			// (set) Token: 0x060008E4 RID: 2276 RVA: 0x000318BC File Offset: 0x0002FABC
			public unsafe NamingStrategy namingStrategy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeFieldInfoPtr_namingStrategy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedNanaVoStsSt2.NativeFieldInfoPtr_namingStrategy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006E5 RID: 1765
			private static readonly IntPtr NativeFieldInfoPtr_namingStrategy;

			// Token: 0x040006E6 RID: 1766
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006E7 RID: 1767
			private static readonly IntPtr NativeMethodInfoPtr__CreateDynamicContract_b__0_Internal_String_String_0;
		}

		// Token: 0x020000C5 RID: 197
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass80_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique : Object
		{
			// Token: 0x060008E5 RID: 2277 RVA: 0x000318E4 File Offset: 0x0002FAE4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E6 RID: 2278 RVA: 0x00031930 File Offset: 0x0002FB30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887843, XrefRangeEnd = 887849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CreateShouldSerializeTest_b__0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeMethodInfoPtr__CreateShouldSerializeTest_b__0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008E7 RID: 2279 RVA: 0x00031998 File Offset: 0x0002FB98
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass80_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeFieldInfoPtr_shouldSerializeCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr, "shouldSerializeCall");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr, 100664429);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeMethodInfoPtr__CreateShouldSerializeTest_b__0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique>.NativeClassPtr, 100664430);
			}

			// Token: 0x060008E8 RID: 2280 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700024C RID: 588
			// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00031A00 File Offset: 0x0002FC00
			// (set) Token: 0x060008EA RID: 2282 RVA: 0x00031A34 File Offset: 0x0002FC34
			public unsafe MethodCall<Object, Object> shouldSerializeCall
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeFieldInfoPtr_shouldSerializeCall);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedMe2ObshObUnique.NativeFieldInfoPtr_shouldSerializeCall), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006E8 RID: 1768
			private static readonly IntPtr NativeFieldInfoPtr_shouldSerializeCall;

			// Token: 0x040006E9 RID: 1769
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006EA RID: 1770
			private static readonly IntPtr NativeMethodInfoPtr__CreateShouldSerializeTest_b__0_Internal_Boolean_Object_0;
		}

		// Token: 0x020000C6 RID: 198
		[ObfuscatedName("Newtonsoft.Json.Serialization.DefaultContractResolver/<>c__DisplayClass81_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique : Object
		{
			// Token: 0x060008EB RID: 2283 RVA: 0x00031A5C File Offset: 0x0002FC5C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008EC RID: 2284 RVA: 0x00031AA8 File Offset: 0x0002FCA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887849, XrefRangeEnd = 887852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SetIsSpecifiedActions_b__0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeMethodInfoPtr__SetIsSpecifiedActions_b__0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008ED RID: 2285 RVA: 0x00031B10 File Offset: 0x0002FD10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique()
			{
				Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultContractResolver>.NativeClassPtr, "<>c__DisplayClass81_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeFieldInfoPtr_specifiedPropertyGet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr, "specifiedPropertyGet");
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr, 100664431);
				DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeMethodInfoPtr__SetIsSpecifiedActions_b__0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique>.NativeClassPtr, 100664432);
			}

			// Token: 0x060008EE RID: 2286 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700024D RID: 589
			// (get) Token: 0x060008EF RID: 2287 RVA: 0x00031B78 File Offset: 0x0002FD78
			// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00031BAC File Offset: 0x0002FDAC
			public unsafe Func<Object, Object> specifiedPropertyGet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeFieldInfoPtr_specifiedPropertyGet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultContractResolver.ObjectCompilerGeneratedNPrivateSealedFu2ObspObUnique.NativeFieldInfoPtr_specifiedPropertyGet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006EB RID: 1771
			private static readonly IntPtr NativeFieldInfoPtr_specifiedPropertyGet;

			// Token: 0x040006EC RID: 1772
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006ED RID: 1773
			private static readonly IntPtr NativeMethodInfoPtr__SetIsSpecifiedActions_b__0_Internal_Boolean_Object_0;
		}
	}
}
