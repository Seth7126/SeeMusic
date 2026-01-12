using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000EE RID: 238
	public class JsonSerializerProxy : JsonSerializer
	{
		// Token: 0x06000BB2 RID: 2994 RVA: 0x000413F4 File Offset: 0x0003F5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893834, XrefRangeEnd = 893835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void add_Error(EventHandler<ErrorEventArgs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_add_Error_Public_Virtual_add_Void_EventHandler_1_ErrorEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00041458 File Offset: 0x0003F658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893835, XrefRangeEnd = 893836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void remove_Error(EventHandler<ErrorEventArgs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_remove_Error_Public_Virtual_rem_Void_EventHandler_1_ErrorEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000338 RID: 824
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x000414BC File Offset: 0x0003F6BC
		public unsafe override IReferenceResolver ReferenceResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893836, XrefRangeEnd = 893837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_set_Void_IReferenceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00041520 File Offset: 0x0003F720
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x00041584 File Offset: 0x0003F784
		public unsafe override ITraceWriter TraceWriter
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893837, XrefRangeEnd = 893838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_get_ITraceWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893838, XrefRangeEnd = 893839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_set_Void_ITraceWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700033A RID: 826
		// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x000415E8 File Offset: 0x0003F7E8
		public unsafe override IEqualityComparer EqualityComparer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893839, XrefRangeEnd = 893840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_set_Void_IEqualityComparer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0004164C File Offset: 0x0003F84C
		public unsafe override JsonConverterCollection Converters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893840, XrefRangeEnd = 893841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_Converters_Public_Virtual_get_JsonConverterCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverterCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700033C RID: 828
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000416B0 File Offset: 0x0003F8B0
		public unsafe override DefaultValueHandling DefaultValueHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893841, XrefRangeEnd = 893842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_set_Void_DefaultValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00041710 File Offset: 0x0003F910
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x00041774 File Offset: 0x0003F974
		public unsafe override IContractResolver ContractResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893842, XrefRangeEnd = 893843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_get_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893843, XrefRangeEnd = 893844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_set_Void_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700033E RID: 830
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x000417D8 File Offset: 0x0003F9D8
		public unsafe override MissingMemberHandling MissingMemberHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893844, XrefRangeEnd = 893845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_set_Void_MissingMemberHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00041838 File Offset: 0x0003FA38
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00041894 File Offset: 0x0003FA94
		public unsafe override NullValueHandling NullValueHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893845, XrefRangeEnd = 893846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_get_NullValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893846, XrefRangeEnd = 893847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_set_Void_NullValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000340 RID: 832
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x000418F4 File Offset: 0x0003FAF4
		public unsafe override ObjectCreationHandling ObjectCreationHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893847, XrefRangeEnd = 893848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_set_Void_ObjectCreationHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000341 RID: 833
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00041954 File Offset: 0x0003FB54
		public unsafe override ReferenceLoopHandling ReferenceLoopHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893848, XrefRangeEnd = 893849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_set_Void_ReferenceLoopHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000342 RID: 834
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x000419B4 File Offset: 0x0003FBB4
		public unsafe override PreserveReferencesHandling PreserveReferencesHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893849, XrefRangeEnd = 893850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_set_Void_PreserveReferencesHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000343 RID: 835
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00041A14 File Offset: 0x0003FC14
		public unsafe override TypeNameHandling TypeNameHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893850, XrefRangeEnd = 893851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_set_Void_TypeNameHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00041A74 File Offset: 0x0003FC74
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00041AD0 File Offset: 0x0003FCD0
		public unsafe override MetadataPropertyHandling MetadataPropertyHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893851, XrefRangeEnd = 893852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_get_MetadataPropertyHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893852, XrefRangeEnd = 893853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_set_Void_MetadataPropertyHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000345 RID: 837
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x00041B30 File Offset: 0x0003FD30
		public unsafe override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893853, XrefRangeEnd = 893854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_set_Void_TypeNameAssemblyFormatHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000346 RID: 838
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00041B90 File Offset: 0x0003FD90
		public unsafe override ConstructorHandling ConstructorHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893854, XrefRangeEnd = 893855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_set_Void_ConstructorHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000347 RID: 839
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x00041BF0 File Offset: 0x0003FDF0
		public unsafe override ISerializationBinder SerializationBinder
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893855, XrefRangeEnd = 893856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_set_Void_ISerializationBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00041C54 File Offset: 0x0003FE54
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x00041CAC File Offset: 0x0003FEAC
		public unsafe override StreamingContext Context
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_Context_Public_Virtual_get_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StreamingContext(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_Context_Public_Virtual_set_Void_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00041D18 File Offset: 0x0003FF18
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x00041D74 File Offset: 0x0003FF74
		public unsafe override Formatting Formatting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893856, XrefRangeEnd = 893857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_Formatting_Public_Virtual_get_Formatting_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893857, XrefRangeEnd = 893858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_Formatting_Public_Virtual_set_Void_Formatting_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00041DD4 File Offset: 0x0003FFD4
		public unsafe override Nullable<int> MaxDepth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893858, XrefRangeEnd = 893859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_get_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00041E2C File Offset: 0x0004002C
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00041E88 File Offset: 0x00040088
		public unsafe override bool CheckAdditionalContent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893859, XrefRangeEnd = 893860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893860, XrefRangeEnd = 893861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00041EE8 File Offset: 0x000400E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 893861, RefRangeEnd = 893862, XrefRangeStart = 893861, XrefRangeEnd = 893861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerInternalBase GetInternalSerializer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerProxy.NativeMethodInfoPtr_GetInternalSerializer_Internal_JsonSerializerInternalBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerInternalBase>(intPtr3) : null;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00041F40 File Offset: 0x00040140
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 893869, RefRangeEnd = 893871, XrefRangeStart = 893862, XrefRangeEnd = 893869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerProxy(JsonSerializerInternalReader serializerReader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializerReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerProxy.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00041FA4 File Offset: 0x000401A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 893878, RefRangeEnd = 893880, XrefRangeStart = 893871, XrefRangeEnd = 893878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializerWriter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerProxy.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00042008 File Offset: 0x00040208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893880, XrefRangeEnd = 893882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object DeserializeInternal(JsonReader reader, Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_Object_JsonReader_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00042098 File Offset: 0x00040298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893882, XrefRangeEnd = 893885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PopulateInternal(JsonReader reader, Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_Void_JsonReader_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00042114 File Offset: 0x00040314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893885, XrefRangeEnd = 893888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SerializeInternal(JsonWriter jsonWriter, Object value, Type rootType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rootType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializerProxy.NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_Void_JsonWriter_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000421A8 File Offset: 0x000403A8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSerializerProxy()
		{
			Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonSerializerProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr);
			JsonSerializerProxy.NativeFieldInfoPtr__serializerReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, "_serializerReader");
			JsonSerializerProxy.NativeFieldInfoPtr__serializerWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, "_serializerWriter");
			JsonSerializerProxy.NativeFieldInfoPtr__serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, "_serializer");
			JsonSerializerProxy.NativeMethodInfoPtr_add_Error_Public_Virtual_add_Void_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664768);
			JsonSerializerProxy.NativeMethodInfoPtr_remove_Error_Public_Virtual_rem_Void_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664769);
			JsonSerializerProxy.NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_set_Void_IReferenceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664770);
			JsonSerializerProxy.NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_get_ITraceWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664771);
			JsonSerializerProxy.NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_set_Void_ITraceWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664772);
			JsonSerializerProxy.NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_set_Void_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664773);
			JsonSerializerProxy.NativeMethodInfoPtr_get_Converters_Public_Virtual_get_JsonConverterCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664774);
			JsonSerializerProxy.NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_set_Void_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664775);
			JsonSerializerProxy.NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664776);
			JsonSerializerProxy.NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_set_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664777);
			JsonSerializerProxy.NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_set_Void_MissingMemberHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664778);
			JsonSerializerProxy.NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_get_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664779);
			JsonSerializerProxy.NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_set_Void_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664780);
			JsonSerializerProxy.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_set_Void_ObjectCreationHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664781);
			JsonSerializerProxy.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_set_Void_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664782);
			JsonSerializerProxy.NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_set_Void_PreserveReferencesHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664783);
			JsonSerializerProxy.NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_set_Void_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664784);
			JsonSerializerProxy.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_get_MetadataPropertyHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664785);
			JsonSerializerProxy.NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_set_Void_MetadataPropertyHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664786);
			JsonSerializerProxy.NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_set_Void_TypeNameAssemblyFormatHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664787);
			JsonSerializerProxy.NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_set_Void_ConstructorHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664788);
			JsonSerializerProxy.NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_set_Void_ISerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664789);
			JsonSerializerProxy.NativeMethodInfoPtr_get_Context_Public_Virtual_get_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664790);
			JsonSerializerProxy.NativeMethodInfoPtr_set_Context_Public_Virtual_set_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664791);
			JsonSerializerProxy.NativeMethodInfoPtr_get_Formatting_Public_Virtual_get_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664792);
			JsonSerializerProxy.NativeMethodInfoPtr_set_Formatting_Public_Virtual_set_Void_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664793);
			JsonSerializerProxy.NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664794);
			JsonSerializerProxy.NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664795);
			JsonSerializerProxy.NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664796);
			JsonSerializerProxy.NativeMethodInfoPtr_GetInternalSerializer_Internal_JsonSerializerInternalBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664797);
			JsonSerializerProxy.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664798);
			JsonSerializerProxy.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664799);
			JsonSerializerProxy.NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_Object_JsonReader_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664800);
			JsonSerializerProxy.NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_Void_JsonReader_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664801);
			JsonSerializerProxy.NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_Void_JsonWriter_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerProxy>.NativeClassPtr, 100664802);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000424D0 File Offset: 0x000406D0
		public JsonSerializerProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x000424DC File Offset: 0x000406DC
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00042510 File Offset: 0x00040710
		public unsafe JsonSerializerInternalReader _serializerReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializerReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerInternalReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializerReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00042538 File Offset: 0x00040738
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x0004256C File Offset: 0x0004076C
		public unsafe JsonSerializerInternalWriter _serializerWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializerWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerInternalWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializerWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x00042594 File Offset: 0x00040794
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x000425C8 File Offset: 0x000407C8
		public unsafe JsonSerializer _serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerProxy.NativeFieldInfoPtr__serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeFieldInfoPtr__serializerReader;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeFieldInfoPtr__serializerWriter;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeFieldInfoPtr__serializer;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_add_Error_Public_Virtual_add_Void_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_remove_Error_Public_Virtual_rem_Void_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_set_Void_IReferenceResolver_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_get_ITraceWriter_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_set_Void_ITraceWriter_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_set_Void_IEqualityComparer_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_get_Converters_Public_Virtual_get_JsonConverterCollection_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_set_Void_DefaultValueHandling_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_get_IContractResolver_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_set_Void_IContractResolver_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_set_Void_MissingMemberHandling_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_get_NullValueHandling_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_set_Void_NullValueHandling_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_set_Void_ObjectCreationHandling_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_set_Void_ReferenceLoopHandling_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_set_Void_PreserveReferencesHandling_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_set_Void_TypeNameHandling_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_get_MetadataPropertyHandling_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_set_Void_MetadataPropertyHandling_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_set_Void_TypeNameAssemblyFormatHandling_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_set_Void_ConstructorHandling_0;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_set_Void_ISerializationBinder_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_Virtual_get_StreamingContext_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_set_Context_Public_Virtual_set_Void_StreamingContext_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_get_Formatting_Public_Virtual_get_Formatting_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_set_Formatting_Public_Virtual_set_Void_Formatting_0;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_get_Nullable_1_Int32_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_get_Boolean_0;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_GetInternalSerializer_Internal_JsonSerializerInternalBase_0;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalReader_0;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonSerializerInternalWriter_0;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_Object_JsonReader_Type_0;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_Void_JsonReader_Object_0;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_Void_JsonWriter_Object_Type_0;
	}
}
