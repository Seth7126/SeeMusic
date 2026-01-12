using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E6 RID: 230
	public class JsonSerializerInternalBase : Object
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x0003BF18 File Offset: 0x0003A118
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 890958, RefRangeEnd = 890960, XrefRangeStart = 890951, XrefRangeEnd = 890958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerInternalBase(JsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr__ctor_Protected_Void_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0003BF7C File Offset: 0x0003A17C
		public unsafe BidirectionalDictionary<string, Object> DefaultReferenceMappings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890960, XrefRangeEnd = 890978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr_get_DefaultReferenceMappings_Internal_get_BidirectionalDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BidirectionalDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0003BFD4 File Offset: 0x0003A1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890978, XrefRangeEnd = 890980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullValueHandling ResolvedNullValueHandling(JsonObjectContract containerContract, JsonProperty property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr_ResolvedNullValueHandling_Protected_NullValueHandling_JsonObjectContract_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0003C054 File Offset: 0x0003A254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890980, XrefRangeEnd = 890989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrorContext GetErrorContext(Object currentObject, Object member, string path, Exception error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr_GetErrorContext_Private_ErrorContext_Object_Object_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ErrorContext>(intPtr3) : null;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0003C10C File Offset: 0x0003A30C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 890997, RefRangeEnd = 891013, XrefRangeStart = 890989, XrefRangeEnd = 890997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearErrorContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr_ClearErrorContext_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0003C150 File Offset: 0x0003A350
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 891063, RefRangeEnd = 891077, XrefRangeStart = 891013, XrefRangeEnd = 891063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsErrorHandled(Object currentObject, JsonContract contract, Object keyValue, IJsonLineInfo lineInfo, string path, Exception ex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lineInfo);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.NativeMethodInfoPtr_IsErrorHandled_Protected_Boolean_Object_JsonContract_Object_IJsonLineInfo_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0003C230 File Offset: 0x0003A430
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSerializerInternalBase()
		{
			Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonSerializerInternalBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr);
			JsonSerializerInternalBase.NativeFieldInfoPtr__currentErrorContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "_currentErrorContext");
			JsonSerializerInternalBase.NativeFieldInfoPtr__mappings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "_mappings");
			JsonSerializerInternalBase.NativeFieldInfoPtr_Serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "Serializer");
			JsonSerializerInternalBase.NativeFieldInfoPtr_TraceWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "TraceWriter");
			JsonSerializerInternalBase.NativeFieldInfoPtr_InternalSerializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "InternalSerializer");
			JsonSerializerInternalBase.NativeMethodInfoPtr__ctor_Protected_Void_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664662);
			JsonSerializerInternalBase.NativeMethodInfoPtr_get_DefaultReferenceMappings_Internal_get_BidirectionalDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664663);
			JsonSerializerInternalBase.NativeMethodInfoPtr_ResolvedNullValueHandling_Protected_NullValueHandling_JsonObjectContract_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664664);
			JsonSerializerInternalBase.NativeMethodInfoPtr_GetErrorContext_Private_ErrorContext_Object_Object_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664665);
			JsonSerializerInternalBase.NativeMethodInfoPtr_ClearErrorContext_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664666);
			JsonSerializerInternalBase.NativeMethodInfoPtr_IsErrorHandled_Protected_Boolean_Object_JsonContract_Object_IJsonLineInfo_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, 100664667);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonSerializerInternalBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x0003C33C File Offset: 0x0003A53C
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x0003C370 File Offset: 0x0003A570
		public unsafe ErrorContext _currentErrorContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr__currentErrorContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ErrorContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr__currentErrorContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x0003C398 File Offset: 0x0003A598
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x0003C3CC File Offset: 0x0003A5CC
		public unsafe BidirectionalDictionary<string, Object> _mappings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr__mappings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BidirectionalDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr__mappings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0003C3F4 File Offset: 0x0003A5F4
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0003C428 File Offset: 0x0003A628
		public unsafe JsonSerializer Serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_Serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_Serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0003C450 File Offset: 0x0003A650
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x0003C484 File Offset: 0x0003A684
		public unsafe ITraceWriter TraceWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_TraceWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITraceWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_TraceWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0003C4AC File Offset: 0x0003A6AC
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0003C4E0 File Offset: 0x0003A6E0
		public unsafe JsonSerializerProxy InternalSerializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_InternalSerializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalBase.NativeFieldInfoPtr_InternalSerializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr__currentErrorContext;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr__mappings;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeFieldInfoPtr_Serializer;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr_TraceWriter;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeFieldInfoPtr_InternalSerializer;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_JsonSerializer_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultReferenceMappings_Internal_get_BidirectionalDictionary_2_String_Object_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_ResolvedNullValueHandling_Protected_NullValueHandling_JsonObjectContract_JsonProperty_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_GetErrorContext_Private_ErrorContext_Object_Object_String_Exception_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_ClearErrorContext_Protected_Void_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_IsErrorHandled_Protected_Boolean_Object_JsonContract_Object_IJsonLineInfo_String_Exception_0;

		// Token: 0x020000E7 RID: 231
		public class ReferenceEqualsEqualityComparer : Object
		{
			// Token: 0x06000B25 RID: 2853 RVA: 0x0003C508 File Offset: 0x0003A708
			[CallerCount(0)]
			public unsafe virtual bool System_Collections_Generic_IEqualityComparer_System_Object__Equals(Object x, Object y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B26 RID: 2854 RVA: 0x0003C588 File Offset: 0x0003A788
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890950, XrefRangeEnd = 890951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_Collections_Generic_IEqualityComparer_System_Object__GetHashCode(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__GetHashCode_Private_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B27 RID: 2855 RVA: 0x0003C5F0 File Offset: 0x0003A7F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReferenceEqualsEqualityComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B28 RID: 2856 RVA: 0x0003C63C File Offset: 0x0003A83C
			// Note: this type is marked as 'beforefieldinit'.
			static ReferenceEqualsEqualityComparer()
			{
				Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSerializerInternalBase>.NativeClassPtr, "ReferenceEqualsEqualityComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr);
				JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr, 100664668);
				JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__GetHashCode_Private_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr, 100664669);
				JsonSerializerInternalBase.ReferenceEqualsEqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalBase.ReferenceEqualsEqualityComparer>.NativeClassPtr, 100664670);
			}

			// Token: 0x06000B29 RID: 2857 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ReferenceEqualsEqualityComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000863 RID: 2147
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0;

			// Token: 0x04000864 RID: 2148
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__GetHashCode_Private_Virtual_Final_New_Int32_Object_0;

			// Token: 0x04000865 RID: 2149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
