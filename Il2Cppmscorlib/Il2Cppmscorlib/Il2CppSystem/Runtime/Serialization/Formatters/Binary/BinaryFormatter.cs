using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FF RID: 1279
	public sealed class BinaryFormatter : Object
	{
		// Token: 0x17000E9D RID: 3741
		// (set) Token: 0x06003E0B RID: 15883 RVA: 0x001532F8 File Offset: 0x001514F8
		public unsafe FormatterAssemblyStyle AssemblyFormat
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_set_AssemblyFormat_Public_set_Void_FormatterAssemblyStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (set) Token: 0x06003E0C RID: 15884 RVA: 0x0015334C File Offset: 0x0015154C
		public unsafe ISurrogateSelector SurrogateSelector
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_set_SurrogateSelector_Public_Virtual_Final_New_set_Void_ISurrogateSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003E0D RID: 15885 RVA: 0x001533A8 File Offset: 0x001515A8
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1330474, RefRangeEnd = 1330493, XrefRangeStart = 1330470, XrefRangeEnd = 1330474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryFormatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x001533F4 File Offset: 0x001515F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1330496, RefRangeEnd = 1330498, XrefRangeStart = 1330493, XrefRangeEnd = 1330496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryFormatter(ISurrogateSelector selector, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr__ctor_Public_Void_ISurrogateSelector_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x00153474 File Offset: 0x00151674
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1330499, RefRangeEnd = 1330510, XrefRangeStart = 1330498, XrefRangeEnd = 1330499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(Stream serializationStream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003E10 RID: 15888 RVA: 0x001534E4 File Offset: 0x001516E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1330575, RefRangeEnd = 1330580, XrefRangeStart = 1330510, XrefRangeEnd = 1330575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Deserialize_Internal_Object_Stream_HeaderHandler_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x0015357C File Offset: 0x0015177C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330580, XrefRangeEnd = 1330581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(Stream serializationStream, HeaderHandler handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_HeaderHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x00153604 File Offset: 0x00151804
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1330582, RefRangeEnd = 1330590, XrefRangeStart = 1330581, XrefRangeEnd = 1330582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Stream serializationStream, Object graph)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x00153678 File Offset: 0x00151878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330590, XrefRangeEnd = 1330591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Stream serializationStream, Object graph, Il2CppReferenceArray<Header> headers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_Il2CppReferenceArray_1_Header_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x00153704 File Offset: 0x00151904
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1330644, RefRangeEnd = 1330649, XrefRangeStart = 1330591, XrefRangeEnd = 1330644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Stream serializationStream, Object graph, Il2CppReferenceArray<Header> headers, bool fCheck)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(headers);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_Serialize_Internal_Void_Stream_Object_Il2CppReferenceArray_1_Header_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x001537A0 File Offset: 0x001519A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1330680, RefRangeEnd = 1330684, XrefRangeStart = 1330649, XrefRangeEnd = 1330680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeInformation GetTypeInformation(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryFormatter.NativeMethodInfoPtr_GetTypeInformation_Internal_Static_TypeInformation_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInformation>(intPtr3) : null;
			}
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x00153800 File Offset: 0x00151A00
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryFormatter()
		{
			Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr);
			BinaryFormatter.NativeFieldInfoPtr_m_surrogates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_surrogates");
			BinaryFormatter.NativeFieldInfoPtr_m_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_context");
			BinaryFormatter.NativeFieldInfoPtr_m_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_binder");
			BinaryFormatter.NativeFieldInfoPtr_m_typeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_typeFormat");
			BinaryFormatter.NativeFieldInfoPtr_m_assemblyFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_assemblyFormat");
			BinaryFormatter.NativeFieldInfoPtr_m_securityLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_securityLevel");
			BinaryFormatter.NativeFieldInfoPtr_m_crossAppDomainArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "m_crossAppDomainArray");
			BinaryFormatter.NativeFieldInfoPtr_typeNameCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, "typeNameCache");
			BinaryFormatter.NativeMethodInfoPtr_set_AssemblyFormat_Public_set_Void_FormatterAssemblyStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671728);
			BinaryFormatter.NativeMethodInfoPtr_set_SurrogateSelector_Public_Virtual_Final_New_set_Void_ISurrogateSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671729);
			BinaryFormatter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671730);
			BinaryFormatter.NativeMethodInfoPtr__ctor_Public_Void_ISurrogateSelector_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671731);
			BinaryFormatter.NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671732);
			BinaryFormatter.NativeMethodInfoPtr_Deserialize_Internal_Object_Stream_HeaderHandler_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671733);
			BinaryFormatter.NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_HeaderHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671734);
			BinaryFormatter.NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671735);
			BinaryFormatter.NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_Il2CppReferenceArray_1_Header_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671736);
			BinaryFormatter.NativeMethodInfoPtr_Serialize_Internal_Void_Stream_Object_Il2CppReferenceArray_1_Header_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671737);
			BinaryFormatter.NativeMethodInfoPtr_GetTypeInformation_Internal_Static_TypeInformation_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryFormatter>.NativeClassPtr, 100671738);
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06003E18 RID: 15896 RVA: 0x001539AC File Offset: 0x00151BAC
		// (set) Token: 0x06003E19 RID: 15897 RVA: 0x001539E0 File Offset: 0x00151BE0
		public unsafe ISurrogateSelector m_surrogates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_surrogates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISurrogateSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_surrogates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003E1A RID: 15898 RVA: 0x00153A08 File Offset: 0x00151C08
		// (set) Token: 0x06003E1B RID: 15899 RVA: 0x00153A3A File Offset: 0x00151C3A
		public StreamingContext m_context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003E1C RID: 15900 RVA: 0x00153A70 File Offset: 0x00151C70
		// (set) Token: 0x06003E1D RID: 15901 RVA: 0x00153AA4 File Offset: 0x00151CA4
		public unsafe SerializationBinder m_binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_binder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x00153ACC File Offset: 0x00151CCC
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x00153AF4 File Offset: 0x00151CF4
		public unsafe FormatterTypeStyle m_typeFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_typeFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_typeFormat)) = value;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x00153B18 File Offset: 0x00151D18
		// (set) Token: 0x06003E21 RID: 15905 RVA: 0x00153B40 File Offset: 0x00151D40
		public unsafe FormatterAssemblyStyle m_assemblyFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_assemblyFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_assemblyFormat)) = value;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x00153B64 File Offset: 0x00151D64
		// (set) Token: 0x06003E23 RID: 15907 RVA: 0x00153B8C File Offset: 0x00151D8C
		public unsafe TypeFilterLevel m_securityLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_securityLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_securityLevel)) = value;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x00153BB0 File Offset: 0x00151DB0
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x00153BE4 File Offset: 0x00151DE4
		public unsafe Il2CppReferenceArray<Object> m_crossAppDomainArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_crossAppDomainArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryFormatter.NativeFieldInfoPtr_m_crossAppDomainArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x00153C0C File Offset: 0x00151E0C
		// (set) Token: 0x06003E27 RID: 15911 RVA: 0x00153C37 File Offset: 0x00151E37
		public unsafe static Dictionary<Type, TypeInformation> typeNameCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinaryFormatter.NativeFieldInfoPtr_typeNameCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, TypeInformation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinaryFormatter.NativeFieldInfoPtr_typeNameCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003479 RID: 13433
		private static readonly IntPtr NativeFieldInfoPtr_m_surrogates;

		// Token: 0x0400347A RID: 13434
		private static readonly IntPtr NativeFieldInfoPtr_m_context;

		// Token: 0x0400347B RID: 13435
		private static readonly IntPtr NativeFieldInfoPtr_m_binder;

		// Token: 0x0400347C RID: 13436
		private static readonly IntPtr NativeFieldInfoPtr_m_typeFormat;

		// Token: 0x0400347D RID: 13437
		private static readonly IntPtr NativeFieldInfoPtr_m_assemblyFormat;

		// Token: 0x0400347E RID: 13438
		private static readonly IntPtr NativeFieldInfoPtr_m_securityLevel;

		// Token: 0x0400347F RID: 13439
		private static readonly IntPtr NativeFieldInfoPtr_m_crossAppDomainArray;

		// Token: 0x04003480 RID: 13440
		private static readonly IntPtr NativeFieldInfoPtr_typeNameCache;

		// Token: 0x04003481 RID: 13441
		private static readonly IntPtr NativeMethodInfoPtr_set_AssemblyFormat_Public_set_Void_FormatterAssemblyStyle_0;

		// Token: 0x04003482 RID: 13442
		private static readonly IntPtr NativeMethodInfoPtr_set_SurrogateSelector_Public_Virtual_Final_New_set_Void_ISurrogateSelector_0;

		// Token: 0x04003483 RID: 13443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003484 RID: 13444
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ISurrogateSelector_StreamingContext_0;

		// Token: 0x04003485 RID: 13445
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_0;

		// Token: 0x04003486 RID: 13446
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Internal_Object_Stream_HeaderHandler_Boolean_0;

		// Token: 0x04003487 RID: 13447
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Virtual_Final_New_Object_Stream_HeaderHandler_0;

		// Token: 0x04003488 RID: 13448
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_0;

		// Token: 0x04003489 RID: 13449
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Public_Virtual_Final_New_Void_Stream_Object_Il2CppReferenceArray_1_Header_0;

		// Token: 0x0400348A RID: 13450
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Internal_Void_Stream_Object_Il2CppReferenceArray_1_Header_Boolean_0;

		// Token: 0x0400348B RID: 13451
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeInformation_Internal_Static_TypeInformation_Type_0;
	}
}
