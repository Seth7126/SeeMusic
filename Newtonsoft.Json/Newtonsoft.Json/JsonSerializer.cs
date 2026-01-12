using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200002B RID: 43
	public class JsonSerializer : Object
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000941C File Offset: 0x0000761C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879474, XrefRangeEnd = 879479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_Error(EventHandler<ErrorEventArgs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_add_Error_Public_Virtual_New_add_Void_EventHandler_1_ErrorEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009480 File Offset: 0x00007680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879479, XrefRangeEnd = 879484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_Error(EventHandler<ErrorEventArgs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_remove_Error_Public_Virtual_New_rem_Void_EventHandler_1_ErrorEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000094 RID: 148
		// (set) Token: 0x06000186 RID: 390 RVA: 0x000094E4 File Offset: 0x000076E4
		public unsafe virtual IReferenceResolver ReferenceResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879484, XrefRangeEnd = 879493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_New_set_Void_IReferenceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009548 File Offset: 0x00007748
		public unsafe virtual ISerializationBinder SerializationBinder
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879493, XrefRangeEnd = 879502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_New_set_Void_ISerializationBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000188 RID: 392 RVA: 0x000095AC File Offset: 0x000077AC
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00009610 File Offset: 0x00007810
		public unsafe virtual ITraceWriter TraceWriter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_New_get_ITraceWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_New_set_Void_ITraceWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00009674 File Offset: 0x00007874
		public unsafe virtual IEqualityComparer EqualityComparer
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_New_set_Void_IEqualityComparer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (set) Token: 0x0600018B RID: 395 RVA: 0x000096D8 File Offset: 0x000078D8
		public unsafe virtual TypeNameHandling TypeNameHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_New_set_Void_TypeNameHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000099 RID: 153
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00009738 File Offset: 0x00007938
		public unsafe virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_New_set_Void_TypeNameAssemblyFormatHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00009798 File Offset: 0x00007998
		public unsafe virtual PreserveReferencesHandling PreserveReferencesHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_New_set_Void_PreserveReferencesHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (set) Token: 0x0600018E RID: 398 RVA: 0x000097F8 File Offset: 0x000079F8
		public unsafe virtual ReferenceLoopHandling ReferenceLoopHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_New_set_Void_ReferenceLoopHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00009858 File Offset: 0x00007A58
		public unsafe virtual MissingMemberHandling MissingMemberHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_New_set_Void_MissingMemberHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000098B8 File Offset: 0x00007AB8
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00009914 File Offset: 0x00007B14
		public unsafe virtual NullValueHandling NullValueHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_New_get_NullValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_New_set_Void_NullValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00009974 File Offset: 0x00007B74
		public unsafe virtual DefaultValueHandling DefaultValueHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_New_set_Void_DefaultValueHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000099D4 File Offset: 0x00007BD4
		public unsafe virtual ObjectCreationHandling ObjectCreationHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_New_set_Void_ObjectCreationHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00009A34 File Offset: 0x00007C34
		public unsafe virtual ConstructorHandling ConstructorHandling
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_New_set_Void_ConstructorHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00009A94 File Offset: 0x00007C94
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009AF0 File Offset: 0x00007CF0
		public unsafe virtual MetadataPropertyHandling MetadataPropertyHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_New_get_MetadataPropertyHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_New_set_Void_MetadataPropertyHandling_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009B50 File Offset: 0x00007D50
		public unsafe virtual JsonConverterCollection Converters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879502, XrefRangeEnd = 879509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_Converters_Public_Virtual_New_get_JsonConverterCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverterCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00009BB4 File Offset: 0x00007DB4
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00009C18 File Offset: 0x00007E18
		public unsafe virtual IContractResolver ContractResolver
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_New_get_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879509, XrefRangeEnd = 879518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_New_set_Void_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00009C7C File Offset: 0x00007E7C
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009CD4 File Offset: 0x00007ED4
		public unsafe virtual StreamingContext Context
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_Context_Public_Virtual_New_get_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StreamingContext(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879518, XrefRangeEnd = 879519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_Context_Public_Virtual_New_set_Void_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00009D40 File Offset: 0x00007F40
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009D9C File Offset: 0x00007F9C
		public unsafe virtual Formatting Formatting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879519, XrefRangeEnd = 879520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_Formatting_Public_Virtual_New_get_Formatting_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879520, XrefRangeEnd = 879523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_Formatting_Public_Virtual_New_set_Void_Formatting_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00009DFC File Offset: 0x00007FFC
		public unsafe virtual Nullable<int> MaxDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_New_get_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00009E54 File Offset: 0x00008054
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009EB0 File Offset: 0x000080B0
		public unsafe virtual bool CheckAdditionalContent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879523, XrefRangeEnd = 879524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879524, XrefRangeEnd = 879527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00009F10 File Offset: 0x00008110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879527, XrefRangeEnd = 879528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCheckAdditionalContentSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_IsCheckAdditionalContentSet_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009F60 File Offset: 0x00008160
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 879549, RefRangeEnd = 879551, XrefRangeStart = 879528, XrefRangeEnd = 879549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00009FAC File Offset: 0x000081AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879551, XrefRangeEnd = 879575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSerializer Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr3) : null;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00009FF4 File Offset: 0x000081F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879600, RefRangeEnd = 879601, XrefRangeStart = 879575, XrefRangeEnd = 879600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSerializer Create(JsonSerializerSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr3) : null;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A054 File Offset: 0x00008254
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 879634, RefRangeEnd = 879642, XrefRangeStart = 879601, XrefRangeEnd = 879634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSerializer CreateDefault()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr3) : null;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000A09C File Offset: 0x0000829C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879642, XrefRangeEnd = 879644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonSerializer CreateDefault(JsonSerializerSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr3) : null;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000A0FC File Offset: 0x000082FC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 879697, RefRangeEnd = 879704, XrefRangeStart = 879644, XrefRangeEnd = 879697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_ApplySerializerSettings_Private_Static_Void_JsonSerializer_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000A160 File Offset: 0x00008360
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 879704, RefRangeEnd = 879707, XrefRangeStart = 879704, XrefRangeEnd = 879704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Populate(JsonReader reader, Object target)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000A1D4 File Offset: 0x000083D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879707, XrefRangeEnd = 879751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PopulateInternal(JsonReader reader, Object target)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_New_Void_JsonReader_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000A250 File Offset: 0x00008450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879758, RefRangeEnd = 879759, XrefRangeStart = 879751, XrefRangeEnd = 879758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Deserialize<T>(JsonReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.MethodInfoStoreGeneric_Deserialize_Public_T_JsonReader_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000A2B4 File Offset: 0x000084B4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 879759, RefRangeEnd = 879768, XrefRangeStart = 879759, XrefRangeEnd = 879759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(JsonReader reader, Type objectType)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A33C File Offset: 0x0000853C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879768, XrefRangeEnd = 879807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object DeserializeInternal(JsonReader reader, Type objectType)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_New_Object_JsonReader_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000A3CC File Offset: 0x000085CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 879853, RefRangeEnd = 879856, XrefRangeStart = 879807, XrefRangeEnd = 879853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupReader(JsonReader reader, out CultureInfo previousCulture, out Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, out Nullable<DateParseHandling> previousDateParseHandling, out Nullable<FloatParseHandling> previousFloatParseHandling, out Nullable<int> previousMaxDepth, out string previousDateFormatString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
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
			ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr6 = 0;
			ptr7 = &intPtr6;
			IntPtr intPtr8;
			IntPtr intPtr7 = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_SetupReader_Internal_Void_JsonReader_byref_CultureInfo_byref_Nullable_1_DateTimeZoneHandling_byref_Nullable_1_DateParseHandling_byref_Nullable_1_FloatParseHandling_byref_Nullable_1_Int32_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr8);
			Il2CppException.RaiseExceptionIfNecessary(intPtr8);
			IntPtr intPtr9 = intPtr;
			previousCulture = ((intPtr9 == 0) ? null : new CultureInfo(intPtr9));
			IntPtr intPtr10 = intPtr2;
			previousDateTimeZoneHandling = ((intPtr10 == 0) ? null : new Nullable(intPtr10));
			IntPtr intPtr11 = intPtr3;
			previousDateParseHandling = ((intPtr11 == 0) ? null : new Nullable(intPtr11));
			IntPtr intPtr12 = intPtr4;
			previousFloatParseHandling = ((intPtr12 == 0) ? null : new Nullable(intPtr12));
			IntPtr intPtr13 = intPtr5;
			previousMaxDepth = ((intPtr13 == 0) ? null : new Nullable(intPtr13));
			previousDateFormatString = IL2CPP.Il2CppStringToManaged(intPtr6);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A538 File Offset: 0x00008738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879856, XrefRangeEnd = 879874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetReader(JsonReader reader, CultureInfo previousCulture, Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, Nullable<DateParseHandling> previousDateParseHandling, Nullable<FloatParseHandling> previousFloatParseHandling, Nullable<int> previousMaxDepth, string previousDateFormatString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previousCulture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(previousDateTimeZoneHandling));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(previousDateParseHandling));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(previousFloatParseHandling));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(previousMaxDepth));
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(previousDateFormatString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_ResetReader_Private_Void_JsonReader_CultureInfo_Nullable_1_DateTimeZoneHandling_Nullable_1_DateParseHandling_Nullable_1_FloatParseHandling_Nullable_1_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000A638 File Offset: 0x00008838
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 879874, RefRangeEnd = 879877, XrefRangeStart = 879874, XrefRangeEnd = 879874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(JsonWriter jsonWriter, Object value, Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A6C4 File Offset: 0x000088C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 879877, RefRangeEnd = 879882, XrefRangeStart = 879877, XrefRangeEnd = 879877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(JsonWriter jsonWriter, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000A738 File Offset: 0x00008938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879882, XrefRangeEnd = 879887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TraceJsonReader CreateTraceJsonReader(JsonReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_CreateTraceJsonReader_Private_TraceJsonReader_JsonReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TraceJsonReader>(intPtr3) : null;
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000A7A8 File Offset: 0x000089A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879887, XrefRangeEnd = 879955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SerializeInternal(JsonWriter jsonWriter, Object value, Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonWriter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSerializer.NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_New_Void_JsonWriter_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A83C File Offset: 0x00008A3C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 879960, RefRangeEnd = 879965, XrefRangeStart = 879955, XrefRangeEnd = 879960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReferenceResolver GetReferenceResolver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_GetReferenceResolver_Internal_IReferenceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReferenceResolver>(intPtr3) : null;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000A894 File Offset: 0x00008A94
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 879972, RefRangeEnd = 879984, XrefRangeStart = 879965, XrefRangeEnd = 879972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonConverter GetMatchingConverter(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_GetMatchingConverter_Internal_JsonConverter_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000A904 File Offset: 0x00008B04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 879992, RefRangeEnd = 879994, XrefRangeStart = 879984, XrefRangeEnd = 879992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(converters);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_GetMatchingConverter_Internal_Static_JsonConverter_IList_1_JsonConverter_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000A97C File Offset: 0x00008B7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879994, RefRangeEnd = 879995, XrefRangeStart = 879994, XrefRangeEnd = 879994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnError(ErrorEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializer.NativeMethodInfoPtr_OnError_Internal_Void_ErrorEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSerializer()
		{
			Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonSerializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr);
			JsonSerializer.NativeFieldInfoPtr__typeNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_typeNameHandling");
			JsonSerializer.NativeFieldInfoPtr__typeNameAssemblyFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_typeNameAssemblyFormatHandling");
			JsonSerializer.NativeFieldInfoPtr__preserveReferencesHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_preserveReferencesHandling");
			JsonSerializer.NativeFieldInfoPtr__referenceLoopHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_referenceLoopHandling");
			JsonSerializer.NativeFieldInfoPtr__missingMemberHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_missingMemberHandling");
			JsonSerializer.NativeFieldInfoPtr__objectCreationHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_objectCreationHandling");
			JsonSerializer.NativeFieldInfoPtr__nullValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_nullValueHandling");
			JsonSerializer.NativeFieldInfoPtr__defaultValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_defaultValueHandling");
			JsonSerializer.NativeFieldInfoPtr__constructorHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_constructorHandling");
			JsonSerializer.NativeFieldInfoPtr__metadataPropertyHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_metadataPropertyHandling");
			JsonSerializer.NativeFieldInfoPtr__converters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_converters");
			JsonSerializer.NativeFieldInfoPtr__contractResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_contractResolver");
			JsonSerializer.NativeFieldInfoPtr__traceWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_traceWriter");
			JsonSerializer.NativeFieldInfoPtr__equalityComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_equalityComparer");
			JsonSerializer.NativeFieldInfoPtr__serializationBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_serializationBinder");
			JsonSerializer.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_context");
			JsonSerializer.NativeFieldInfoPtr__referenceResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_referenceResolver");
			JsonSerializer.NativeFieldInfoPtr__formatting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_formatting");
			JsonSerializer.NativeFieldInfoPtr__dateFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_dateFormatHandling");
			JsonSerializer.NativeFieldInfoPtr__dateTimeZoneHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_dateTimeZoneHandling");
			JsonSerializer.NativeFieldInfoPtr__dateParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_dateParseHandling");
			JsonSerializer.NativeFieldInfoPtr__floatFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_floatFormatHandling");
			JsonSerializer.NativeFieldInfoPtr__floatParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_floatParseHandling");
			JsonSerializer.NativeFieldInfoPtr__stringEscapeHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_stringEscapeHandling");
			JsonSerializer.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_culture");
			JsonSerializer.NativeFieldInfoPtr__maxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_maxDepth");
			JsonSerializer.NativeFieldInfoPtr__maxDepthSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_maxDepthSet");
			JsonSerializer.NativeFieldInfoPtr__checkAdditionalContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_checkAdditionalContent");
			JsonSerializer.NativeFieldInfoPtr__dateFormatString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_dateFormatString");
			JsonSerializer.NativeFieldInfoPtr__dateFormatStringSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "_dateFormatStringSet");
			JsonSerializer.NativeFieldInfoPtr_Error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, "Error");
			JsonSerializer.NativeMethodInfoPtr_add_Error_Public_Virtual_New_add_Void_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663471);
			JsonSerializer.NativeMethodInfoPtr_remove_Error_Public_Virtual_New_rem_Void_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663472);
			JsonSerializer.NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_New_set_Void_IReferenceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663473);
			JsonSerializer.NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_New_set_Void_ISerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663474);
			JsonSerializer.NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_New_get_ITraceWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663475);
			JsonSerializer.NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_New_set_Void_ITraceWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663476);
			JsonSerializer.NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_New_set_Void_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663477);
			JsonSerializer.NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_New_set_Void_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663478);
			JsonSerializer.NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_New_set_Void_TypeNameAssemblyFormatHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663479);
			JsonSerializer.NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_New_set_Void_PreserveReferencesHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663480);
			JsonSerializer.NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_New_set_Void_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663481);
			JsonSerializer.NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_New_set_Void_MissingMemberHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663482);
			JsonSerializer.NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_New_get_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663483);
			JsonSerializer.NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_New_set_Void_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663484);
			JsonSerializer.NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_New_set_Void_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663485);
			JsonSerializer.NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_New_set_Void_ObjectCreationHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663486);
			JsonSerializer.NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_New_set_Void_ConstructorHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663487);
			JsonSerializer.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_New_get_MetadataPropertyHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663488);
			JsonSerializer.NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_New_set_Void_MetadataPropertyHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663489);
			JsonSerializer.NativeMethodInfoPtr_get_Converters_Public_Virtual_New_get_JsonConverterCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663490);
			JsonSerializer.NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_New_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663491);
			JsonSerializer.NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_New_set_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663492);
			JsonSerializer.NativeMethodInfoPtr_get_Context_Public_Virtual_New_get_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663493);
			JsonSerializer.NativeMethodInfoPtr_set_Context_Public_Virtual_New_set_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663494);
			JsonSerializer.NativeMethodInfoPtr_get_Formatting_Public_Virtual_New_get_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663495);
			JsonSerializer.NativeMethodInfoPtr_set_Formatting_Public_Virtual_New_set_Void_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663496);
			JsonSerializer.NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_New_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663497);
			JsonSerializer.NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663498);
			JsonSerializer.NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663499);
			JsonSerializer.NativeMethodInfoPtr_IsCheckAdditionalContentSet_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663500);
			JsonSerializer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663501);
			JsonSerializer.NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663502);
			JsonSerializer.NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663503);
			JsonSerializer.NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663504);
			JsonSerializer.NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663505);
			JsonSerializer.NativeMethodInfoPtr_ApplySerializerSettings_Private_Static_Void_JsonSerializer_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663506);
			JsonSerializer.NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663507);
			JsonSerializer.NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_New_Void_JsonReader_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663508);
			JsonSerializer.NativeMethodInfoPtr_Deserialize_Public_T_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663509);
			JsonSerializer.NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663510);
			JsonSerializer.NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_New_Object_JsonReader_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663511);
			JsonSerializer.NativeMethodInfoPtr_SetupReader_Internal_Void_JsonReader_byref_CultureInfo_byref_Nullable_1_DateTimeZoneHandling_byref_Nullable_1_DateParseHandling_byref_Nullable_1_FloatParseHandling_byref_Nullable_1_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663512);
			JsonSerializer.NativeMethodInfoPtr_ResetReader_Private_Void_JsonReader_CultureInfo_Nullable_1_DateTimeZoneHandling_Nullable_1_DateParseHandling_Nullable_1_FloatParseHandling_Nullable_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663513);
			JsonSerializer.NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663514);
			JsonSerializer.NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663515);
			JsonSerializer.NativeMethodInfoPtr_CreateTraceJsonReader_Private_TraceJsonReader_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663516);
			JsonSerializer.NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_New_Void_JsonWriter_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663517);
			JsonSerializer.NativeMethodInfoPtr_GetReferenceResolver_Internal_IReferenceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663518);
			JsonSerializer.NativeMethodInfoPtr_GetMatchingConverter_Internal_JsonConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663519);
			JsonSerializer.NativeMethodInfoPtr_GetMatchingConverter_Internal_Static_JsonConverter_IList_1_JsonConverter_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663520);
			JsonSerializer.NativeMethodInfoPtr_OnError_Internal_Void_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr, 100663521);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000B070 File Offset: 0x00009270
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000B098 File Offset: 0x00009298
		public unsafe TypeNameHandling _typeNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__typeNameHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__typeNameHandling)) = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B0BC File Offset: 0x000092BC
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000B0E4 File Offset: 0x000092E4
		public unsafe TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__typeNameAssemblyFormatHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__typeNameAssemblyFormatHandling)) = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000B108 File Offset: 0x00009308
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000B130 File Offset: 0x00009330
		public unsafe PreserveReferencesHandling _preserveReferencesHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__preserveReferencesHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__preserveReferencesHandling)) = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000B154 File Offset: 0x00009354
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000B17C File Offset: 0x0000937C
		public unsafe ReferenceLoopHandling _referenceLoopHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__referenceLoopHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__referenceLoopHandling)) = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000B1A0 File Offset: 0x000093A0
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000B1C8 File Offset: 0x000093C8
		public unsafe MissingMemberHandling _missingMemberHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__missingMemberHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__missingMemberHandling)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000B1EC File Offset: 0x000093EC
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000B214 File Offset: 0x00009414
		public unsafe ObjectCreationHandling _objectCreationHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__objectCreationHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__objectCreationHandling)) = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000B238 File Offset: 0x00009438
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000B260 File Offset: 0x00009460
		public unsafe NullValueHandling _nullValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__nullValueHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__nullValueHandling)) = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000B284 File Offset: 0x00009484
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000B2AC File Offset: 0x000094AC
		public unsafe DefaultValueHandling _defaultValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__defaultValueHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__defaultValueHandling)) = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000B2D0 File Offset: 0x000094D0
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000B2F8 File Offset: 0x000094F8
		public unsafe ConstructorHandling _constructorHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__constructorHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__constructorHandling)) = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000B31C File Offset: 0x0000951C
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000B344 File Offset: 0x00009544
		public unsafe MetadataPropertyHandling _metadataPropertyHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__metadataPropertyHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__metadataPropertyHandling)) = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000B368 File Offset: 0x00009568
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000B39C File Offset: 0x0000959C
		public unsafe JsonConverterCollection _converters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__converters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverterCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__converters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B3C4 File Offset: 0x000095C4
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000B3F8 File Offset: 0x000095F8
		public unsafe IContractResolver _contractResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__contractResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__contractResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000B420 File Offset: 0x00009620
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000B454 File Offset: 0x00009654
		public unsafe ITraceWriter _traceWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__traceWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__traceWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000B47C File Offset: 0x0000967C
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000B4B0 File Offset: 0x000096B0
		public unsafe IEqualityComparer _equalityComparer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__equalityComparer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__equalityComparer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000B4D8 File Offset: 0x000096D8
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000B50C File Offset: 0x0000970C
		public unsafe ISerializationBinder _serializationBinder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__serializationBinder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISerializationBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__serializationBinder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B534 File Offset: 0x00009734
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B566 File Offset: 0x00009766
		public StreamingContext _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B59C File Offset: 0x0000979C
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B5D0 File Offset: 0x000097D0
		public unsafe IReferenceResolver _referenceResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__referenceResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReferenceResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__referenceResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000B5F8 File Offset: 0x000097F8
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000B62A File Offset: 0x0000982A
		public Nullable<Formatting> _formatting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__formatting);
				return new Nullable<Formatting>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Formatting>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__formatting), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Formatting>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B660 File Offset: 0x00009860
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000B692 File Offset: 0x00009892
		public Nullable<DateFormatHandling> _dateFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatHandling);
				return new Nullable<DateFormatHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateFormatHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateFormatHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B6C8 File Offset: 0x000098C8
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B6FA File Offset: 0x000098FA
		public Nullable<DateTimeZoneHandling> _dateTimeZoneHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateTimeZoneHandling);
				return new Nullable<DateTimeZoneHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTimeZoneHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateTimeZoneHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTimeZoneHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B730 File Offset: 0x00009930
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B762 File Offset: 0x00009962
		public Nullable<DateParseHandling> _dateParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateParseHandling);
				return new Nullable<DateParseHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateParseHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateParseHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateParseHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B798 File Offset: 0x00009998
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B7CA File Offset: 0x000099CA
		public Nullable<FloatFormatHandling> _floatFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__floatFormatHandling);
				return new Nullable<FloatFormatHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<FloatFormatHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__floatFormatHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<FloatFormatHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B800 File Offset: 0x00009A00
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B832 File Offset: 0x00009A32
		public Nullable<FloatParseHandling> _floatParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__floatParseHandling);
				return new Nullable<FloatParseHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<FloatParseHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__floatParseHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<FloatParseHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B868 File Offset: 0x00009A68
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000B89A File Offset: 0x00009A9A
		public Nullable<StringEscapeHandling> _stringEscapeHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__stringEscapeHandling);
				return new Nullable<StringEscapeHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<StringEscapeHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__stringEscapeHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<StringEscapeHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B8D0 File Offset: 0x00009AD0
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000B904 File Offset: 0x00009B04
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000B92C File Offset: 0x00009B2C
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000B95E File Offset: 0x00009B5E
		public Nullable<int> _maxDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__maxDepth);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__maxDepth), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000B994 File Offset: 0x00009B94
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public unsafe bool _maxDepthSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__maxDepthSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__maxDepthSet)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B9E0 File Offset: 0x00009BE0
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000BA12 File Offset: 0x00009C12
		public Nullable<bool> _checkAdditionalContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__checkAdditionalContent);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__checkAdditionalContent), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000BA48 File Offset: 0x00009C48
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000BA71 File Offset: 0x00009C71
		public unsafe string _dateFormatString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000BA98 File Offset: 0x00009C98
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		public unsafe bool _dateFormatStringSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatStringSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr__dateFormatStringSet)) = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000BB18 File Offset: 0x00009D18
		public unsafe EventHandler<ErrorEventArgs> Error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr_Error);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<ErrorEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializer.NativeFieldInfoPtr_Error), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr__typeNameHandling;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeFieldInfoPtr__typeNameAssemblyFormatHandling;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeFieldInfoPtr__preserveReferencesHandling;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeFieldInfoPtr__referenceLoopHandling;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeFieldInfoPtr__missingMemberHandling;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeFieldInfoPtr__objectCreationHandling;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeFieldInfoPtr__nullValueHandling;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueHandling;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr__constructorHandling;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr__metadataPropertyHandling;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr__converters;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr__contractResolver;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr__traceWriter;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr__equalityComparer;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr__serializationBinder;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr__referenceResolver;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr__formatting;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatHandling;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeZoneHandling;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr__dateParseHandling;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeFieldInfoPtr__floatFormatHandling;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr__floatParseHandling;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr__stringEscapeHandling;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr__maxDepth;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr__maxDepthSet;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr__checkAdditionalContent;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatString;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatStringSet;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr_Error;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_add_Error_Public_Virtual_New_add_Void_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_remove_Error_Public_Virtual_New_rem_Void_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferenceResolver_Public_Virtual_New_set_Void_IReferenceResolver_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_set_SerializationBinder_Public_Virtual_New_set_Void_ISerializationBinder_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_get_TraceWriter_Public_Virtual_New_get_ITraceWriter_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_set_TraceWriter_Public_Virtual_New_set_Void_ITraceWriter_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_set_EqualityComparer_Public_Virtual_New_set_Void_IEqualityComparer_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameHandling_Public_Virtual_New_set_Void_TypeNameHandling_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeNameAssemblyFormatHandling_Public_Virtual_New_set_Void_TypeNameAssemblyFormatHandling_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_set_PreserveReferencesHandling_Public_Virtual_New_set_Void_PreserveReferencesHandling_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_set_ReferenceLoopHandling_Public_Virtual_New_set_Void_ReferenceLoopHandling_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_set_MissingMemberHandling_Public_Virtual_New_set_Void_MissingMemberHandling_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_get_NullValueHandling_Public_Virtual_New_get_NullValueHandling_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_set_NullValueHandling_Public_Virtual_New_set_Void_NullValueHandling_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueHandling_Public_Virtual_New_set_Void_DefaultValueHandling_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectCreationHandling_Public_Virtual_New_set_Void_ObjectCreationHandling_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_set_ConstructorHandling_Public_Virtual_New_set_Void_ConstructorHandling_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_Virtual_New_get_MetadataPropertyHandling_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_set_MetadataPropertyHandling_Public_Virtual_New_set_Void_MetadataPropertyHandling_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_get_Converters_Public_Virtual_New_get_JsonConverterCollection_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_get_ContractResolver_Public_Virtual_New_get_IContractResolver_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_set_ContractResolver_Public_Virtual_New_set_Void_IContractResolver_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_Virtual_New_get_StreamingContext_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_set_Context_Public_Virtual_New_set_Void_StreamingContext_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_get_Formatting_Public_Virtual_New_get_Formatting_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_set_Formatting_Public_Virtual_New_set_Void_Formatting_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDepth_Public_Virtual_New_get_Nullable_1_Int32_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckAdditionalContent_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckAdditionalContent_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_IsCheckAdditionalContentSet_Internal_Boolean_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_JsonSerializer_JsonSerializerSettings_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefault_Public_Static_JsonSerializer_JsonSerializerSettings_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_ApplySerializerSettings_Private_Static_Void_JsonSerializer_JsonSerializerSettings_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_PopulateInternal_Internal_Virtual_New_Void_JsonReader_Object_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_T_JsonReader_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeInternal_Internal_Virtual_New_Object_JsonReader_Type_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_SetupReader_Internal_Void_JsonReader_byref_CultureInfo_byref_Nullable_1_DateTimeZoneHandling_byref_Nullable_1_DateParseHandling_byref_Nullable_1_FloatParseHandling_byref_Nullable_1_Int32_byref_String_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_ResetReader_Private_Void_JsonReader_CultureInfo_Nullable_1_DateTimeZoneHandling_Nullable_1_DateParseHandling_Nullable_1_FloatParseHandling_Nullable_1_Int32_String_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_Type_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Void_JsonWriter_Object_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_CreateTraceJsonReader_Private_TraceJsonReader_JsonReader_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_SerializeInternal_Internal_Virtual_New_Void_JsonWriter_Object_Type_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_GetReferenceResolver_Internal_IReferenceResolver_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_GetMatchingConverter_Internal_JsonConverter_Type_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_GetMatchingConverter_Internal_Static_JsonConverter_IList_1_JsonConverter_Type_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_OnError_Internal_Void_ErrorEventArgs_0;

		// Token: 0x0200002C RID: 44
		private sealed class MethodInfoStoreGeneric_Deserialize_Public_T_JsonReader_0<T>
		{
			// Token: 0x0400017E RID: 382
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSerializer.NativeMethodInfoPtr_Deserialize_Public_T_JsonReader_0, Il2CppClassPointerStore<JsonSerializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
