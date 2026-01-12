using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200002D RID: 45
	public class JsonSerializerSettings : Object
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000BB94 File Offset: 0x00009D94
		public unsafe ReferenceLoopHandling ReferenceLoopHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879995, XrefRangeEnd = 879996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_ReferenceLoopHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000BBE4 File Offset: 0x00009DE4
		public unsafe MissingMemberHandling MissingMemberHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879996, XrefRangeEnd = 879997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_MissingMemberHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000BC34 File Offset: 0x00009E34
		public unsafe ObjectCreationHandling ObjectCreationHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879997, XrefRangeEnd = 879998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_ObjectCreationHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000BC84 File Offset: 0x00009E84
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000BCD4 File Offset: 0x00009ED4
		public unsafe NullValueHandling NullValueHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879998, XrefRangeEnd = 879999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 880002, RefRangeEnd = 880004, XrefRangeStart = 879999, XrefRangeEnd = 880002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_NullValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000BD28 File Offset: 0x00009F28
		public unsafe DefaultValueHandling DefaultValueHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880004, XrefRangeEnd = 880005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000BD78 File Offset: 0x00009F78
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public unsafe IList<JsonConverter> Converters
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_Converters_Public_get_IList_1_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<JsonConverter>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_set_Converters_Public_set_Void_IList_1_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000BE2C File Offset: 0x0000A02C
		public unsafe PreserveReferencesHandling PreserveReferencesHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880005, XrefRangeEnd = 880006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_PreserveReferencesHandling_Public_get_PreserveReferencesHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BE7C File Offset: 0x0000A07C
		public unsafe TypeNameHandling TypeNameHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880006, XrefRangeEnd = 880007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000BECC File Offset: 0x0000A0CC
		public unsafe MetadataPropertyHandling MetadataPropertyHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880007, XrefRangeEnd = 880008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_get_MetadataPropertyHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BF1C File Offset: 0x0000A11C
		public unsafe TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880008, XrefRangeEnd = 880009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_TypeNameAssemblyFormatHandling_Public_get_TypeNameAssemblyFormatHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public unsafe ConstructorHandling ConstructorHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880009, XrefRangeEnd = 880010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_ConstructorHandling_Public_get_ConstructorHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000C014 File Offset: 0x0000A214
		public unsafe IContractResolver ContractResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000C070 File Offset: 0x0000A270
		public unsafe IEqualityComparer EqualityComparer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_EqualityComparer_Public_get_IEqualityComparer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr3) : null;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		public unsafe Func<IReferenceResolver> ReferenceResolverProvider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_ReferenceResolverProvider_Public_get_Func_1_IReferenceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<IReferenceResolver>>(intPtr3) : null;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000C120 File Offset: 0x0000A320
		public unsafe ITraceWriter TraceWriter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_TraceWriter_Public_get_ITraceWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr3) : null;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000C178 File Offset: 0x0000A378
		public unsafe ISerializationBinder SerializationBinder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_SerializationBinder_Public_get_ISerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISerializationBinder>(intPtr3) : null;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public unsafe EventHandler<ErrorEventArgs> Error
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_Error_Public_get_EventHandler_1_ErrorEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventHandler<ErrorEventArgs>>(intPtr3) : null;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C228 File Offset: 0x0000A428
		public unsafe StreamingContext Context
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880010, XrefRangeEnd = 880013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr_get_Context_Public_get_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StreamingContext(intPtr);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000C274 File Offset: 0x0000A474
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 880022, RefRangeEnd = 880027, XrefRangeStart = 880013, XrefRangeEnd = 880022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSerializerSettings()
		{
			Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonSerializerSettings");
			JsonSerializerSettings.NativeFieldInfoPtr_DefaultContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "DefaultContext");
			JsonSerializerSettings.NativeFieldInfoPtr_DefaultCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "DefaultCulture");
			JsonSerializerSettings.NativeFieldInfoPtr__formatting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_formatting");
			JsonSerializerSettings.NativeFieldInfoPtr__dateFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_dateFormatHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__dateTimeZoneHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_dateTimeZoneHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__dateParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_dateParseHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__floatFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_floatFormatHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__floatParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_floatParseHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__stringEscapeHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_stringEscapeHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_culture");
			JsonSerializerSettings.NativeFieldInfoPtr__checkAdditionalContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_checkAdditionalContent");
			JsonSerializerSettings.NativeFieldInfoPtr__maxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_maxDepth");
			JsonSerializerSettings.NativeFieldInfoPtr__maxDepthSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_maxDepthSet");
			JsonSerializerSettings.NativeFieldInfoPtr__dateFormatString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_dateFormatString");
			JsonSerializerSettings.NativeFieldInfoPtr__dateFormatStringSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_dateFormatStringSet");
			JsonSerializerSettings.NativeFieldInfoPtr__typeNameAssemblyFormatHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_typeNameAssemblyFormatHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__defaultValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_defaultValueHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__preserveReferencesHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_preserveReferencesHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__nullValueHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_nullValueHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__objectCreationHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_objectCreationHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__missingMemberHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_missingMemberHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__referenceLoopHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_referenceLoopHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_context");
			JsonSerializerSettings.NativeFieldInfoPtr__constructorHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_constructorHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__typeNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_typeNameHandling");
			JsonSerializerSettings.NativeFieldInfoPtr__metadataPropertyHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "_metadataPropertyHandling");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IList_1_JsonConverter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<Converters>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<ContractResolver>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IEqualityComparer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<EqualityComparer>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_Func_1_IReferenceResolver_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<ReferenceResolverProvider>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ITraceWriter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<TraceWriter>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ISerializationBinder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<SerializationBinder>k__BackingField");
			JsonSerializerSettings.NativeFieldInfoPtr_field_Private_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, "<Error>k__BackingField");
			JsonSerializerSettings.NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_ReferenceLoopHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663522);
			JsonSerializerSettings.NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_MissingMemberHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663523);
			JsonSerializerSettings.NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_ObjectCreationHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663524);
			JsonSerializerSettings.NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663525);
			JsonSerializerSettings.NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_NullValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663526);
			JsonSerializerSettings.NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663527);
			JsonSerializerSettings.NativeMethodInfoPtr_get_Converters_Public_get_IList_1_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663528);
			JsonSerializerSettings.NativeMethodInfoPtr_set_Converters_Public_set_Void_IList_1_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663529);
			JsonSerializerSettings.NativeMethodInfoPtr_get_PreserveReferencesHandling_Public_get_PreserveReferencesHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663530);
			JsonSerializerSettings.NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663531);
			JsonSerializerSettings.NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_get_MetadataPropertyHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663532);
			JsonSerializerSettings.NativeMethodInfoPtr_get_TypeNameAssemblyFormatHandling_Public_get_TypeNameAssemblyFormatHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663533);
			JsonSerializerSettings.NativeMethodInfoPtr_get_ConstructorHandling_Public_get_ConstructorHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663534);
			JsonSerializerSettings.NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663535);
			JsonSerializerSettings.NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663536);
			JsonSerializerSettings.NativeMethodInfoPtr_get_EqualityComparer_Public_get_IEqualityComparer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663537);
			JsonSerializerSettings.NativeMethodInfoPtr_get_ReferenceResolverProvider_Public_get_Func_1_IReferenceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663538);
			JsonSerializerSettings.NativeMethodInfoPtr_get_TraceWriter_Public_get_ITraceWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663539);
			JsonSerializerSettings.NativeMethodInfoPtr_get_SerializationBinder_Public_get_ISerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663540);
			JsonSerializerSettings.NativeMethodInfoPtr_get_Error_Public_get_EventHandler_1_ErrorEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663541);
			JsonSerializerSettings.NativeMethodInfoPtr_get_Context_Public_get_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663542);
			JsonSerializerSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerSettings>.NativeClassPtr, 100663544);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonSerializerSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000C734 File Offset: 0x0000A934
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000C777 File Offset: 0x0000A977
		public unsafe static StreamingContext DefaultContext
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(JsonSerializerSettings.NativeFieldInfoPtr_DefaultContext, intPtr);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSerializerSettings.NativeFieldInfoPtr_DefaultContext, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000C794 File Offset: 0x0000A994
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000C7BF File Offset: 0x0000A9BF
		public unsafe static CultureInfo DefaultCulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSerializerSettings.NativeFieldInfoPtr_DefaultCulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSerializerSettings.NativeFieldInfoPtr_DefaultCulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000C806 File Offset: 0x0000AA06
		public Nullable<Formatting> _formatting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__formatting);
				return new Nullable<Formatting>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<Formatting>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__formatting), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<Formatting>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000C83C File Offset: 0x0000AA3C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000C86E File Offset: 0x0000AA6E
		public Nullable<DateFormatHandling> _dateFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatHandling);
				return new Nullable<DateFormatHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateFormatHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateFormatHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000C8D6 File Offset: 0x0000AAD6
		public Nullable<DateTimeZoneHandling> _dateTimeZoneHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateTimeZoneHandling);
				return new Nullable<DateTimeZoneHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateTimeZoneHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateTimeZoneHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateTimeZoneHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000C90C File Offset: 0x0000AB0C
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000C93E File Offset: 0x0000AB3E
		public Nullable<DateParseHandling> _dateParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateParseHandling);
				return new Nullable<DateParseHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DateParseHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateParseHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DateParseHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000C974 File Offset: 0x0000AB74
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000C9A6 File Offset: 0x0000ABA6
		public Nullable<FloatFormatHandling> _floatFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__floatFormatHandling);
				return new Nullable<FloatFormatHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<FloatFormatHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__floatFormatHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<FloatFormatHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000CA0E File Offset: 0x0000AC0E
		public Nullable<FloatParseHandling> _floatParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__floatParseHandling);
				return new Nullable<FloatParseHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<FloatParseHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__floatParseHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<FloatParseHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000CA44 File Offset: 0x0000AC44
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000CA76 File Offset: 0x0000AC76
		public Nullable<StringEscapeHandling> _stringEscapeHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__stringEscapeHandling);
				return new Nullable<StringEscapeHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<StringEscapeHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__stringEscapeHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<StringEscapeHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000CAAC File Offset: 0x0000ACAC
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000CB08 File Offset: 0x0000AD08
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000CB3A File Offset: 0x0000AD3A
		public Nullable<bool> _checkAdditionalContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__checkAdditionalContent);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__checkAdditionalContent), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000CB70 File Offset: 0x0000AD70
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000CBA2 File Offset: 0x0000ADA2
		public Nullable<int> _maxDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__maxDepth);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__maxDepth), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000CC00 File Offset: 0x0000AE00
		public unsafe bool _maxDepthSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__maxDepthSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__maxDepthSet)) = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000CC24 File Offset: 0x0000AE24
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000CC4D File Offset: 0x0000AE4D
		public unsafe string _dateFormatString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000CC74 File Offset: 0x0000AE74
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		public unsafe bool _dateFormatStringSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatStringSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__dateFormatStringSet)) = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000CCF2 File Offset: 0x0000AEF2
		public Nullable<TypeNameAssemblyFormatHandling> _typeNameAssemblyFormatHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__typeNameAssemblyFormatHandling);
				return new Nullable<TypeNameAssemblyFormatHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TypeNameAssemblyFormatHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__typeNameAssemblyFormatHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TypeNameAssemblyFormatHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000CD28 File Offset: 0x0000AF28
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000CD5A File Offset: 0x0000AF5A
		public Nullable<DefaultValueHandling> _defaultValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__defaultValueHandling);
				return new Nullable<DefaultValueHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<DefaultValueHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__defaultValueHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<DefaultValueHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000CD90 File Offset: 0x0000AF90
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000CDC2 File Offset: 0x0000AFC2
		public Nullable<PreserveReferencesHandling> _preserveReferencesHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__preserveReferencesHandling);
				return new Nullable<PreserveReferencesHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<PreserveReferencesHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__preserveReferencesHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<PreserveReferencesHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000CE2A File Offset: 0x0000B02A
		public Nullable<NullValueHandling> _nullValueHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__nullValueHandling);
				return new Nullable<NullValueHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<NullValueHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__nullValueHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<NullValueHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000CE60 File Offset: 0x0000B060
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000CE92 File Offset: 0x0000B092
		public Nullable<ObjectCreationHandling> _objectCreationHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__objectCreationHandling);
				return new Nullable<ObjectCreationHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<ObjectCreationHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__objectCreationHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<ObjectCreationHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000CEC8 File Offset: 0x0000B0C8
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000CEFA File Offset: 0x0000B0FA
		public Nullable<MissingMemberHandling> _missingMemberHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__missingMemberHandling);
				return new Nullable<MissingMemberHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<MissingMemberHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__missingMemberHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<MissingMemberHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000CF30 File Offset: 0x0000B130
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000CF62 File Offset: 0x0000B162
		public Nullable<ReferenceLoopHandling> _referenceLoopHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__referenceLoopHandling);
				return new Nullable<ReferenceLoopHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<ReferenceLoopHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__referenceLoopHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<ReferenceLoopHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000CF98 File Offset: 0x0000B198
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000CFCA File Offset: 0x0000B1CA
		public Nullable<StreamingContext> _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__context);
				return new Nullable<StreamingContext>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<StreamingContext>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<StreamingContext>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000D000 File Offset: 0x0000B200
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000D032 File Offset: 0x0000B232
		public Nullable<ConstructorHandling> _constructorHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__constructorHandling);
				return new Nullable<ConstructorHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<ConstructorHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__constructorHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<ConstructorHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000D068 File Offset: 0x0000B268
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000D09A File Offset: 0x0000B29A
		public Nullable<TypeNameHandling> _typeNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__typeNameHandling);
				return new Nullable<TypeNameHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TypeNameHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__typeNameHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TypeNameHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000D102 File Offset: 0x0000B302
		public Nullable<MetadataPropertyHandling> _metadataPropertyHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__metadataPropertyHandling);
				return new Nullable<MetadataPropertyHandling>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<MetadataPropertyHandling>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr__metadataPropertyHandling), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<MetadataPropertyHandling>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000D138 File Offset: 0x0000B338
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000D16C File Offset: 0x0000B36C
		public unsafe IList<JsonConverter> field_Private_IList_1_JsonConverter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IList_1_JsonConverter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<JsonConverter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IList_1_JsonConverter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000D194 File Offset: 0x0000B394
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000D1C8 File Offset: 0x0000B3C8
		public unsafe IContractResolver field_Private_IContractResolver_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IContractResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IContractResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000D224 File Offset: 0x0000B424
		public unsafe IEqualityComparer field_Private_IEqualityComparer_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IEqualityComparer_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_IEqualityComparer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000D24C File Offset: 0x0000B44C
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000D280 File Offset: 0x0000B480
		public unsafe Func<IReferenceResolver> field_Private_Func_1_IReferenceResolver_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_Func_1_IReferenceResolver_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IReferenceResolver>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_Func_1_IReferenceResolver_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		public unsafe ITraceWriter field_Private_ITraceWriter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ITraceWriter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ITraceWriter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000D304 File Offset: 0x0000B504
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000D338 File Offset: 0x0000B538
		public unsafe ISerializationBinder field_Private_ISerializationBinder_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ISerializationBinder_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISerializationBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_ISerializationBinder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000D360 File Offset: 0x0000B560
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000D394 File Offset: 0x0000B594
		public unsafe EventHandler<ErrorEventArgs> field_Private_EventHandler_1_ErrorEventArgs_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_EventHandler_1_ErrorEventArgs_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<ErrorEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerSettings.NativeFieldInfoPtr_field_Private_EventHandler_1_ErrorEventArgs_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_DefaultContext;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_DefaultCulture;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeFieldInfoPtr__formatting;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatHandling;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeZoneHandling;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr__dateParseHandling;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr__floatFormatHandling;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeFieldInfoPtr__floatParseHandling;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr__stringEscapeHandling;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeFieldInfoPtr__checkAdditionalContent;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr__maxDepth;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr__maxDepthSet;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatString;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatStringSet;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr__typeNameAssemblyFormatHandling;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueHandling;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr__preserveReferencesHandling;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeFieldInfoPtr__nullValueHandling;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr__objectCreationHandling;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr__missingMemberHandling;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr__referenceLoopHandling;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr__constructorHandling;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr__typeNameHandling;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr__metadataPropertyHandling;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IList_1_JsonConverter_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IContractResolver_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEqualityComparer_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_1_IReferenceResolver_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITraceWriter_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ISerializationBinder_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceLoopHandling_Public_get_ReferenceLoopHandling_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_get_MissingMemberHandling_Public_get_MissingMemberHandling_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectCreationHandling_Public_get_ObjectCreationHandling_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_get_NullValueHandling_Public_get_NullValueHandling_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_set_NullValueHandling_Public_set_Void_NullValueHandling_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueHandling_Public_get_DefaultValueHandling_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_get_Converters_Public_get_IList_1_JsonConverter_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_set_Converters_Public_set_Void_IList_1_JsonConverter_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_get_PreserveReferencesHandling_Public_get_PreserveReferencesHandling_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameHandling_Public_get_TypeNameHandling_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_get_MetadataPropertyHandling_Public_get_MetadataPropertyHandling_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeNameAssemblyFormatHandling_Public_get_TypeNameAssemblyFormatHandling_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstructorHandling_Public_get_ConstructorHandling_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_get_ContractResolver_Public_get_IContractResolver_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_set_ContractResolver_Public_set_Void_IContractResolver_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_get_EqualityComparer_Public_get_IEqualityComparer_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceResolverProvider_Public_get_Func_1_IReferenceResolver_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_get_TraceWriter_Public_get_ITraceWriter_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializationBinder_Public_get_ISerializationBinder_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_get_EventHandler_1_ErrorEventArgs_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_get_StreamingContext_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
