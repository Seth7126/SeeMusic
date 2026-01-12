using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000125 RID: 293
	public class XmlSerializationReader : XmlSerializationGeneratedCode
	{
		// Token: 0x0600171E RID: 5918 RVA: 0x000809B0 File Offset: 0x0007EBB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517878, RefRangeEnd = 517879, XrefRangeStart = 517838, XrefRangeEnd = 517878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(XmlReader reader, XmlSerializer eventSource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_Initialize_Internal_Void_XmlReader_XmlSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x00080A24 File Offset: 0x0007EC24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517879, XrefRangeEnd = 517883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayList EnsureArrayList(ArrayList list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_EnsureArrayList_Private_ArrayList_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x00080A94 File Offset: 0x0007EC94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517883, XrefRangeEnd = 517887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Hashtable EnsureHashtable(Hashtable hash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_EnsureHashtable_Private_Hashtable_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x00080B04 File Offset: 0x0007ED04
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x00080B50 File Offset: 0x0007ED50
		public unsafe XmlDocument Document
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 517892, RefRangeEnd = 517901, XrefRangeStart = 517887, XrefRangeEnd = 517892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_get_Document_Protected_get_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr3) : null;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x00080BA8 File Offset: 0x0007EDA8
		public unsafe XmlReader Reader
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_get_Reader_Protected_get_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr3) : null;
			}
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00080C00 File Offset: 0x0007EE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517901, XrefRangeEnd = 517907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFixup(XmlSerializationReader.CollectionFixup fixup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Protected_Void_CollectionFixup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00080C5C File Offset: 0x0007EE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517907, XrefRangeEnd = 517913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFixup(XmlSerializationReader.Fixup fixup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Protected_Void_Fixup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00080CB8 File Offset: 0x0007EEB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517919, RefRangeEnd = 517920, XrefRangeStart = 517913, XrefRangeEnd = 517919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFixup(XmlSerializationReader.CollectionItemFixup fixup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Private_Void_CollectionItemFixup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00080D14 File Offset: 0x0007EF14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517938, RefRangeEnd = 517939, XrefRangeStart = 517920, XrefRangeEnd = 517938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddReadCallback(string name, string ns, Type type, XmlSerializationReadCallback read)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(read);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_AddReadCallback_Protected_Void_String_String_Type_XmlSerializationReadCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00080DB8 File Offset: 0x0007EFB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 517944, RefRangeEnd = 517945, XrefRangeStart = 517939, XrefRangeEnd = 517944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTarget(string id, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_AddTarget_Protected_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00080E2C File Offset: 0x0007F02C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 517954, RefRangeEnd = 517956, XrefRangeStart = 517945, XrefRangeEnd = 517954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CurrentTag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_CurrentTag_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x00080E78 File Offset: 0x0007F078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517956, XrefRangeEnd = 517963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateReadOnlyCollectionException(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_CreateReadOnlyCollectionException_Protected_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00080EE8 File Offset: 0x0007F0E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517963, XrefRangeEnd = 517970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateUnknownConstantException(string value, Type enumType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownConstantException_Protected_Exception_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00080F70 File Offset: 0x0007F170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517970, XrefRangeEnd = 517978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateUnknownNodeException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownNodeException_Protected_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00080FC8 File Offset: 0x0007F1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517978, XrefRangeEnd = 518008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception CreateUnknownTypeException(XmlQualifiedName type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownTypeException_Protected_Exception_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00081038 File Offset: 0x0007F238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518008, XrefRangeEnd = 518012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Array EnsureArrayIndex(Array a, int index, Type elementType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_EnsureArrayIndex_Protected_Array_Array_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x000810D0 File Offset: 0x0007F2D0
		[CallerCount(0)]
		public unsafe bool GetNullAttr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_GetNullAttr_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00081120 File Offset: 0x0007F320
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 518017, RefRangeEnd = 518020, XrefRangeStart = 518012, XrefRangeEnd = 518017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetTarget(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_GetTarget_Protected_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00081190 File Offset: 0x0007F390
		[CallerCount(0)]
		public unsafe bool TargetReady(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_TargetReady_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x000811F8 File Offset: 0x0007F3F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 518038, RefRangeEnd = 518043, XrefRangeStart = 518020, XrefRangeEnd = 518038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName GetXsiType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_GetXsiType_Protected_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00081250 File Offset: 0x0007F450
		[CallerCount(0)]
		public unsafe virtual void InitCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReader.NativeMethodInfoPtr_InitCallbacks_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000812A0 File Offset: 0x0007F4A0
		[CallerCount(0)]
		public unsafe virtual void InitIDs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReader.NativeMethodInfoPtr_InitIDs_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000812F0 File Offset: 0x0007F4F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518049, RefRangeEnd = 518050, XrefRangeStart = 518043, XrefRangeEnd = 518049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsXmlnsAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_IsXmlnsAttribute_Protected_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00081358 File Offset: 0x0007F558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518050, XrefRangeEnd = 518065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseWsdlArrayType(XmlAttribute attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ParseWsdlArrayType_Protected_Void_XmlAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001737 RID: 5943 RVA: 0x000813B4 File Offset: 0x0007F5B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518067, RefRangeEnd = 518069, XrefRangeStart = 518065, XrefRangeEnd = 518067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName ReadElementQualifiedName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadElementQualifiedName_Protected_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x06001738 RID: 5944 RVA: 0x0008140C File Offset: 0x0007F60C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518071, RefRangeEnd = 518073, XrefRangeStart = 518069, XrefRangeEnd = 518071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadEndElement_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x00081450 File Offset: 0x0007F650
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 518077, RefRangeEnd = 518085, XrefRangeStart = 518073, XrefRangeEnd = 518077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadNull_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x000814A0 File Offset: 0x0007F6A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518085, XrefRangeEnd = 518087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName ReadNullableQualifiedName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadNullableQualifiedName_Protected_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x000814F8 File Offset: 0x0007F6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518087, XrefRangeEnd = 518088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadNullableString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadNullableString_Protected_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x00081544 File Offset: 0x0007F744
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518090, RefRangeEnd = 518091, XrefRangeStart = 518088, XrefRangeEnd = 518090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadReferencedElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x0008159C File Offset: 0x0007F79C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518098, RefRangeEnd = 518100, XrefRangeStart = 518091, XrefRangeEnd = 518098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationReader.WriteCallbackInfo GetCallbackInfo(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_GetCallbackInfo_Private_WriteCallbackInfo_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationReader.WriteCallbackInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0008160C File Offset: 0x0007F80C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518129, RefRangeEnd = 518131, XrefRangeStart = 518100, XrefRangeEnd = 518129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadReferencedElement(string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x00081694 File Offset: 0x0007F894
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518179, RefRangeEnd = 518181, XrefRangeStart = 518131, XrefRangeEnd = 518179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadList(out Object resultList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadList_Private_Boolean_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				resultList = ((intPtr4 == 0) ? null : new Object(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x00081714 File Offset: 0x0007F914
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518298, RefRangeEnd = 518300, XrefRangeStart = 518181, XrefRangeEnd = 518298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadReferencedElements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElements_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x00081758 File Offset: 0x0007F958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518300, XrefRangeEnd = 518301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadReferencingElement(out string fixupReference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				fixupReference = IL2CPP.Il2CppStringToManaged(intPtr);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x000817D4 File Offset: 0x0007F9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518301, XrefRangeEnd = 518302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadReferencingElement(string name, string ns, out string fixupReference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			fixupReference = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x00081880 File Offset: 0x0007FA80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 518319, RefRangeEnd = 518322, XrefRangeStart = 518302, XrefRangeEnd = 518319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadReferencingElement(string name, string ns, bool elementCanBeType, out string fixupReference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementCanBeType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_Boolean_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			fixupReference = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x00081940 File Offset: 0x0007FB40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518322, XrefRangeEnd = 518328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IXmlSerializable ReadSerializable(IXmlSerializable serializable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadSerializable_Protected_IXmlSerializable_IXmlSerializable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlSerializable>(intPtr3) : null;
			}
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x000819B0 File Offset: 0x0007FBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518328, XrefRangeEnd = 518329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadTypedPrimitive(XmlQualifiedName type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadTypedPrimitive_Protected_Object_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x00081A20 File Offset: 0x0007FC20
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 518358, RefRangeEnd = 518363, XrefRangeStart = 518329, XrefRangeEnd = 518358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadTypedPrimitive(XmlQualifiedName qname, bool reportUnknown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reportUnknown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadTypedPrimitive_Private_Object_XmlQualifiedName_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x00081AA0 File Offset: 0x0007FCA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518364, RefRangeEnd = 518365, XrefRangeStart = 518363, XrefRangeEnd = 518364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNode ReadXmlNode(bool wrapped)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref wrapped;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadXmlNode_Protected_XmlNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x00081B08 File Offset: 0x0007FD08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518365, XrefRangeEnd = 518369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDocument ReadXmlDocument(bool wrapped)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref wrapped;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ReadXmlDocument_Protected_XmlDocument_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr3) : null;
			}
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x00081B70 File Offset: 0x0007FD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518369, XrefRangeEnd = 518372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Array ShrinkArray(Array a, int length, Type elementType, bool isNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ShrinkArray_Protected_Array_Array_Int32_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x00081C1C File Offset: 0x0007FE1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518386, RefRangeEnd = 518388, XrefRangeStart = 518372, XrefRangeEnd = 518386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName ToXmlQualifiedName(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_ToXmlQualifiedName_Protected_XmlQualifiedName_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x00081C8C File Offset: 0x0007FE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518388, XrefRangeEnd = 518398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnknownAttribute(Object o, XmlAttribute attr, string qnames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_UnknownAttribute_Protected_Void_Object_XmlAttribute_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x00081D18 File Offset: 0x0007FF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518398, XrefRangeEnd = 518408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnknownElement(Object o, XmlElement elem, string qnames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elem);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_UnknownElement_Protected_Void_Object_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x00081DA4 File Offset: 0x0007FFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518408, XrefRangeEnd = 518410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnknownNode(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x00081E00 File Offset: 0x00080000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518410, XrefRangeEnd = 518412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnknownNode(Object o, string qnames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x00081E74 File Offset: 0x00080074
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 518433, RefRangeEnd = 518440, XrefRangeStart = 518412, XrefRangeEnd = 518433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnUnknownNode(XmlNode node, Object o, string qnames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qnames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_OnUnknownNode_Private_Void_XmlNode_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x00081F00 File Offset: 0x00080100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518444, RefRangeEnd = 518445, XrefRangeStart = 518440, XrefRangeEnd = 518444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnreferencedObject(string id, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.NativeMethodInfoPtr_UnreferencedObject_Protected_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x00081F74 File Offset: 0x00080174
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationReader()
		{
			Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr);
			XmlSerializationReader.NativeFieldInfoPtr_document = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "document");
			XmlSerializationReader.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "reader");
			XmlSerializationReader.NativeFieldInfoPtr_fixups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "fixups");
			XmlSerializationReader.NativeFieldInfoPtr_collFixups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "collFixups");
			XmlSerializationReader.NativeFieldInfoPtr_collItemFixups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "collItemFixups");
			XmlSerializationReader.NativeFieldInfoPtr_typesCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "typesCallbacks");
			XmlSerializationReader.NativeFieldInfoPtr_noIDTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "noIDTargets");
			XmlSerializationReader.NativeFieldInfoPtr_targets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "targets");
			XmlSerializationReader.NativeFieldInfoPtr_delayedListFixups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "delayedListFixups");
			XmlSerializationReader.NativeFieldInfoPtr_eventSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "eventSource");
			XmlSerializationReader.NativeFieldInfoPtr_delayedFixupId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "delayedFixupId");
			XmlSerializationReader.NativeFieldInfoPtr_referencedObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "referencedObjects");
			XmlSerializationReader.NativeFieldInfoPtr_readCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "readCount");
			XmlSerializationReader.NativeFieldInfoPtr_whileIterationCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "whileIterationCount");
			XmlSerializationReader.NativeFieldInfoPtr_w3SchemaNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "w3SchemaNS");
			XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "w3InstanceNS");
			XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS2000 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "w3InstanceNS2000");
			XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS1999 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "w3InstanceNS1999");
			XmlSerializationReader.NativeFieldInfoPtr_soapNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "soapNS");
			XmlSerializationReader.NativeFieldInfoPtr_wsdlNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "wsdlNS");
			XmlSerializationReader.NativeFieldInfoPtr_nullX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "nullX");
			XmlSerializationReader.NativeFieldInfoPtr_nil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "nil");
			XmlSerializationReader.NativeFieldInfoPtr_typeX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "typeX");
			XmlSerializationReader.NativeFieldInfoPtr_arrayType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "arrayType");
			XmlSerializationReader.NativeFieldInfoPtr_arrayQName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "arrayQName");
			XmlSerializationReader.NativeMethodInfoPtr_Initialize_Internal_Void_XmlReader_XmlSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666582);
			XmlSerializationReader.NativeMethodInfoPtr_EnsureArrayList_Private_ArrayList_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666583);
			XmlSerializationReader.NativeMethodInfoPtr_EnsureHashtable_Private_Hashtable_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666584);
			XmlSerializationReader.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666585);
			XmlSerializationReader.NativeMethodInfoPtr_get_Document_Protected_get_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666586);
			XmlSerializationReader.NativeMethodInfoPtr_get_Reader_Protected_get_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666587);
			XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Protected_Void_CollectionFixup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666588);
			XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Protected_Void_Fixup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666589);
			XmlSerializationReader.NativeMethodInfoPtr_AddFixup_Private_Void_CollectionItemFixup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666590);
			XmlSerializationReader.NativeMethodInfoPtr_AddReadCallback_Protected_Void_String_String_Type_XmlSerializationReadCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666591);
			XmlSerializationReader.NativeMethodInfoPtr_AddTarget_Protected_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666592);
			XmlSerializationReader.NativeMethodInfoPtr_CurrentTag_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666593);
			XmlSerializationReader.NativeMethodInfoPtr_CreateReadOnlyCollectionException_Protected_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666594);
			XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownConstantException_Protected_Exception_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666595);
			XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownNodeException_Protected_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666596);
			XmlSerializationReader.NativeMethodInfoPtr_CreateUnknownTypeException_Protected_Exception_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666597);
			XmlSerializationReader.NativeMethodInfoPtr_EnsureArrayIndex_Protected_Array_Array_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666598);
			XmlSerializationReader.NativeMethodInfoPtr_GetNullAttr_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666599);
			XmlSerializationReader.NativeMethodInfoPtr_GetTarget_Protected_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666600);
			XmlSerializationReader.NativeMethodInfoPtr_TargetReady_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666601);
			XmlSerializationReader.NativeMethodInfoPtr_GetXsiType_Protected_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666602);
			XmlSerializationReader.NativeMethodInfoPtr_InitCallbacks_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666603);
			XmlSerializationReader.NativeMethodInfoPtr_InitIDs_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666604);
			XmlSerializationReader.NativeMethodInfoPtr_IsXmlnsAttribute_Protected_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666605);
			XmlSerializationReader.NativeMethodInfoPtr_ParseWsdlArrayType_Protected_Void_XmlAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666606);
			XmlSerializationReader.NativeMethodInfoPtr_ReadElementQualifiedName_Protected_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666607);
			XmlSerializationReader.NativeMethodInfoPtr_ReadEndElement_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666608);
			XmlSerializationReader.NativeMethodInfoPtr_ReadNull_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666609);
			XmlSerializationReader.NativeMethodInfoPtr_ReadNullableQualifiedName_Protected_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666610);
			XmlSerializationReader.NativeMethodInfoPtr_ReadNullableString_Protected_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666611);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666612);
			XmlSerializationReader.NativeMethodInfoPtr_GetCallbackInfo_Private_WriteCallbackInfo_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666613);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666614);
			XmlSerializationReader.NativeMethodInfoPtr_ReadList_Private_Boolean_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666615);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencedElements_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666616);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666617);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666618);
			XmlSerializationReader.NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666619);
			XmlSerializationReader.NativeMethodInfoPtr_ReadSerializable_Protected_IXmlSerializable_IXmlSerializable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666620);
			XmlSerializationReader.NativeMethodInfoPtr_ReadTypedPrimitive_Protected_Object_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666621);
			XmlSerializationReader.NativeMethodInfoPtr_ReadTypedPrimitive_Private_Object_XmlQualifiedName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666622);
			XmlSerializationReader.NativeMethodInfoPtr_ReadXmlNode_Protected_XmlNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666623);
			XmlSerializationReader.NativeMethodInfoPtr_ReadXmlDocument_Protected_XmlDocument_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666624);
			XmlSerializationReader.NativeMethodInfoPtr_ShrinkArray_Protected_Array_Array_Int32_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666625);
			XmlSerializationReader.NativeMethodInfoPtr_ToXmlQualifiedName_Protected_XmlQualifiedName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666626);
			XmlSerializationReader.NativeMethodInfoPtr_UnknownAttribute_Protected_Void_Object_XmlAttribute_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666627);
			XmlSerializationReader.NativeMethodInfoPtr_UnknownElement_Protected_Void_Object_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666628);
			XmlSerializationReader.NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666629);
			XmlSerializationReader.NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666630);
			XmlSerializationReader.NativeMethodInfoPtr_OnUnknownNode_Private_Void_XmlNode_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666631);
			XmlSerializationReader.NativeMethodInfoPtr_UnreferencedObject_Protected_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, 100666632);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x00082594 File Offset: 0x00080794
		public XmlSerializationReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x000825A0 File Offset: 0x000807A0
		// (set) Token: 0x06001754 RID: 5972 RVA: 0x000825D4 File Offset: 0x000807D4
		public unsafe XmlDocument document
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_document);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_document), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x000825FC File Offset: 0x000807FC
		// (set) Token: 0x06001756 RID: 5974 RVA: 0x00082630 File Offset: 0x00080830
		public unsafe XmlReader reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00082658 File Offset: 0x00080858
		// (set) Token: 0x06001758 RID: 5976 RVA: 0x0008268C File Offset: 0x0008088C
		public unsafe ArrayList fixups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_fixups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_fixups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x000826B4 File Offset: 0x000808B4
		// (set) Token: 0x0600175A RID: 5978 RVA: 0x000826E8 File Offset: 0x000808E8
		public unsafe Hashtable collFixups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_collFixups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_collFixups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00082710 File Offset: 0x00080910
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x00082744 File Offset: 0x00080944
		public unsafe ArrayList collItemFixups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_collItemFixups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_collItemFixups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x0008276C File Offset: 0x0008096C
		// (set) Token: 0x0600175E RID: 5982 RVA: 0x000827A0 File Offset: 0x000809A0
		public unsafe Hashtable typesCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_typesCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_typesCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x000827C8 File Offset: 0x000809C8
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x000827FC File Offset: 0x000809FC
		public unsafe ArrayList noIDTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_noIDTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_noIDTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00082824 File Offset: 0x00080A24
		// (set) Token: 0x06001762 RID: 5986 RVA: 0x00082858 File Offset: 0x00080A58
		public unsafe Hashtable targets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_targets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_targets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x00082880 File Offset: 0x00080A80
		// (set) Token: 0x06001764 RID: 5988 RVA: 0x000828B4 File Offset: 0x00080AB4
		public unsafe Hashtable delayedListFixups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_delayedListFixups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_delayedListFixups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x000828DC File Offset: 0x00080ADC
		// (set) Token: 0x06001766 RID: 5990 RVA: 0x00082910 File Offset: 0x00080B10
		public unsafe XmlSerializer eventSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_eventSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_eventSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00082938 File Offset: 0x00080B38
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x00082960 File Offset: 0x00080B60
		public unsafe int delayedFixupId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_delayedFixupId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_delayedFixupId)) = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x00082984 File Offset: 0x00080B84
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x000829B8 File Offset: 0x00080BB8
		public unsafe Hashtable referencedObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_referencedObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_referencedObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x000829E0 File Offset: 0x00080BE0
		// (set) Token: 0x0600176C RID: 5996 RVA: 0x00082A08 File Offset: 0x00080C08
		public unsafe int readCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_readCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_readCount)) = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x00082A2C File Offset: 0x00080C2C
		// (set) Token: 0x0600176E RID: 5998 RVA: 0x00082A54 File Offset: 0x00080C54
		public unsafe int whileIterationCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_whileIterationCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_whileIterationCount)) = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x0600176F RID: 5999 RVA: 0x00082A78 File Offset: 0x00080C78
		// (set) Token: 0x06001770 RID: 6000 RVA: 0x00082AA1 File Offset: 0x00080CA1
		public unsafe string w3SchemaNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3SchemaNS);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3SchemaNS), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x00082AC8 File Offset: 0x00080CC8
		// (set) Token: 0x06001772 RID: 6002 RVA: 0x00082AF1 File Offset: 0x00080CF1
		public unsafe string w3InstanceNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x00082B18 File Offset: 0x00080D18
		// (set) Token: 0x06001774 RID: 6004 RVA: 0x00082B41 File Offset: 0x00080D41
		public unsafe string w3InstanceNS2000
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS2000);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS2000), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001775 RID: 6005 RVA: 0x00082B68 File Offset: 0x00080D68
		// (set) Token: 0x06001776 RID: 6006 RVA: 0x00082B91 File Offset: 0x00080D91
		public unsafe string w3InstanceNS1999
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS1999);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_w3InstanceNS1999), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001777 RID: 6007 RVA: 0x00082BB8 File Offset: 0x00080DB8
		// (set) Token: 0x06001778 RID: 6008 RVA: 0x00082BE1 File Offset: 0x00080DE1
		public unsafe string soapNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_soapNS);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_soapNS), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x00082C08 File Offset: 0x00080E08
		// (set) Token: 0x0600177A RID: 6010 RVA: 0x00082C31 File Offset: 0x00080E31
		public unsafe string wsdlNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_wsdlNS);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_wsdlNS), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x00082C58 File Offset: 0x00080E58
		// (set) Token: 0x0600177C RID: 6012 RVA: 0x00082C81 File Offset: 0x00080E81
		public unsafe string nullX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_nullX);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_nullX), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x00082CA8 File Offset: 0x00080EA8
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x00082CD1 File Offset: 0x00080ED1
		public unsafe string nil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_nil);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_nil), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x00082CF8 File Offset: 0x00080EF8
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x00082D21 File Offset: 0x00080F21
		public unsafe string typeX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_typeX);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_typeX), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x00082D48 File Offset: 0x00080F48
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x00082D71 File Offset: 0x00080F71
		public unsafe string arrayType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_arrayType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_arrayType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x00082D98 File Offset: 0x00080F98
		// (set) Token: 0x06001784 RID: 6020 RVA: 0x00082DCC File Offset: 0x00080FCC
		public unsafe XmlQualifiedName arrayQName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_arrayQName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.NativeFieldInfoPtr_arrayQName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001327 RID: 4903
		private static readonly IntPtr NativeFieldInfoPtr_document;

		// Token: 0x04001328 RID: 4904
		private static readonly IntPtr NativeFieldInfoPtr_reader;

		// Token: 0x04001329 RID: 4905
		private static readonly IntPtr NativeFieldInfoPtr_fixups;

		// Token: 0x0400132A RID: 4906
		private static readonly IntPtr NativeFieldInfoPtr_collFixups;

		// Token: 0x0400132B RID: 4907
		private static readonly IntPtr NativeFieldInfoPtr_collItemFixups;

		// Token: 0x0400132C RID: 4908
		private static readonly IntPtr NativeFieldInfoPtr_typesCallbacks;

		// Token: 0x0400132D RID: 4909
		private static readonly IntPtr NativeFieldInfoPtr_noIDTargets;

		// Token: 0x0400132E RID: 4910
		private static readonly IntPtr NativeFieldInfoPtr_targets;

		// Token: 0x0400132F RID: 4911
		private static readonly IntPtr NativeFieldInfoPtr_delayedListFixups;

		// Token: 0x04001330 RID: 4912
		private static readonly IntPtr NativeFieldInfoPtr_eventSource;

		// Token: 0x04001331 RID: 4913
		private static readonly IntPtr NativeFieldInfoPtr_delayedFixupId;

		// Token: 0x04001332 RID: 4914
		private static readonly IntPtr NativeFieldInfoPtr_referencedObjects;

		// Token: 0x04001333 RID: 4915
		private static readonly IntPtr NativeFieldInfoPtr_readCount;

		// Token: 0x04001334 RID: 4916
		private static readonly IntPtr NativeFieldInfoPtr_whileIterationCount;

		// Token: 0x04001335 RID: 4917
		private static readonly IntPtr NativeFieldInfoPtr_w3SchemaNS;

		// Token: 0x04001336 RID: 4918
		private static readonly IntPtr NativeFieldInfoPtr_w3InstanceNS;

		// Token: 0x04001337 RID: 4919
		private static readonly IntPtr NativeFieldInfoPtr_w3InstanceNS2000;

		// Token: 0x04001338 RID: 4920
		private static readonly IntPtr NativeFieldInfoPtr_w3InstanceNS1999;

		// Token: 0x04001339 RID: 4921
		private static readonly IntPtr NativeFieldInfoPtr_soapNS;

		// Token: 0x0400133A RID: 4922
		private static readonly IntPtr NativeFieldInfoPtr_wsdlNS;

		// Token: 0x0400133B RID: 4923
		private static readonly IntPtr NativeFieldInfoPtr_nullX;

		// Token: 0x0400133C RID: 4924
		private static readonly IntPtr NativeFieldInfoPtr_nil;

		// Token: 0x0400133D RID: 4925
		private static readonly IntPtr NativeFieldInfoPtr_typeX;

		// Token: 0x0400133E RID: 4926
		private static readonly IntPtr NativeFieldInfoPtr_arrayType;

		// Token: 0x0400133F RID: 4927
		private static readonly IntPtr NativeFieldInfoPtr_arrayQName;

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Void_XmlReader_XmlSerializer_0;

		// Token: 0x04001341 RID: 4929
		private static readonly IntPtr NativeMethodInfoPtr_EnsureArrayList_Private_ArrayList_ArrayList_0;

		// Token: 0x04001342 RID: 4930
		private static readonly IntPtr NativeMethodInfoPtr_EnsureHashtable_Private_Hashtable_Hashtable_0;

		// Token: 0x04001343 RID: 4931
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001344 RID: 4932
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Protected_get_XmlDocument_0;

		// Token: 0x04001345 RID: 4933
		private static readonly IntPtr NativeMethodInfoPtr_get_Reader_Protected_get_XmlReader_0;

		// Token: 0x04001346 RID: 4934
		private static readonly IntPtr NativeMethodInfoPtr_AddFixup_Protected_Void_CollectionFixup_0;

		// Token: 0x04001347 RID: 4935
		private static readonly IntPtr NativeMethodInfoPtr_AddFixup_Protected_Void_Fixup_0;

		// Token: 0x04001348 RID: 4936
		private static readonly IntPtr NativeMethodInfoPtr_AddFixup_Private_Void_CollectionItemFixup_0;

		// Token: 0x04001349 RID: 4937
		private static readonly IntPtr NativeMethodInfoPtr_AddReadCallback_Protected_Void_String_String_Type_XmlSerializationReadCallback_0;

		// Token: 0x0400134A RID: 4938
		private static readonly IntPtr NativeMethodInfoPtr_AddTarget_Protected_Void_String_Object_0;

		// Token: 0x0400134B RID: 4939
		private static readonly IntPtr NativeMethodInfoPtr_CurrentTag_Private_String_0;

		// Token: 0x0400134C RID: 4940
		private static readonly IntPtr NativeMethodInfoPtr_CreateReadOnlyCollectionException_Protected_Exception_String_0;

		// Token: 0x0400134D RID: 4941
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnknownConstantException_Protected_Exception_String_Type_0;

		// Token: 0x0400134E RID: 4942
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnknownNodeException_Protected_Exception_0;

		// Token: 0x0400134F RID: 4943
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnknownTypeException_Protected_Exception_XmlQualifiedName_0;

		// Token: 0x04001350 RID: 4944
		private static readonly IntPtr NativeMethodInfoPtr_EnsureArrayIndex_Protected_Array_Array_Int32_Type_0;

		// Token: 0x04001351 RID: 4945
		private static readonly IntPtr NativeMethodInfoPtr_GetNullAttr_Protected_Boolean_0;

		// Token: 0x04001352 RID: 4946
		private static readonly IntPtr NativeMethodInfoPtr_GetTarget_Protected_Object_String_0;

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr_TargetReady_Private_Boolean_String_0;

		// Token: 0x04001354 RID: 4948
		private static readonly IntPtr NativeMethodInfoPtr_GetXsiType_Protected_XmlQualifiedName_0;

		// Token: 0x04001355 RID: 4949
		private static readonly IntPtr NativeMethodInfoPtr_InitCallbacks_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04001356 RID: 4950
		private static readonly IntPtr NativeMethodInfoPtr_InitIDs_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04001357 RID: 4951
		private static readonly IntPtr NativeMethodInfoPtr_IsXmlnsAttribute_Protected_Boolean_String_0;

		// Token: 0x04001358 RID: 4952
		private static readonly IntPtr NativeMethodInfoPtr_ParseWsdlArrayType_Protected_Void_XmlAttribute_0;

		// Token: 0x04001359 RID: 4953
		private static readonly IntPtr NativeMethodInfoPtr_ReadElementQualifiedName_Protected_XmlQualifiedName_0;

		// Token: 0x0400135A RID: 4954
		private static readonly IntPtr NativeMethodInfoPtr_ReadEndElement_Protected_Void_0;

		// Token: 0x0400135B RID: 4955
		private static readonly IntPtr NativeMethodInfoPtr_ReadNull_Protected_Boolean_0;

		// Token: 0x0400135C RID: 4956
		private static readonly IntPtr NativeMethodInfoPtr_ReadNullableQualifiedName_Protected_XmlQualifiedName_0;

		// Token: 0x0400135D RID: 4957
		private static readonly IntPtr NativeMethodInfoPtr_ReadNullableString_Protected_String_0;

		// Token: 0x0400135E RID: 4958
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_0;

		// Token: 0x0400135F RID: 4959
		private static readonly IntPtr NativeMethodInfoPtr_GetCallbackInfo_Private_WriteCallbackInfo_XmlQualifiedName_0;

		// Token: 0x04001360 RID: 4960
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencedElement_Protected_Object_String_String_0;

		// Token: 0x04001361 RID: 4961
		private static readonly IntPtr NativeMethodInfoPtr_ReadList_Private_Boolean_byref_Object_0;

		// Token: 0x04001362 RID: 4962
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencedElements_Protected_Void_0;

		// Token: 0x04001363 RID: 4963
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_byref_String_0;

		// Token: 0x04001364 RID: 4964
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_byref_String_0;

		// Token: 0x04001365 RID: 4965
		private static readonly IntPtr NativeMethodInfoPtr_ReadReferencingElement_Protected_Object_String_String_Boolean_byref_String_0;

		// Token: 0x04001366 RID: 4966
		private static readonly IntPtr NativeMethodInfoPtr_ReadSerializable_Protected_IXmlSerializable_IXmlSerializable_0;

		// Token: 0x04001367 RID: 4967
		private static readonly IntPtr NativeMethodInfoPtr_ReadTypedPrimitive_Protected_Object_XmlQualifiedName_0;

		// Token: 0x04001368 RID: 4968
		private static readonly IntPtr NativeMethodInfoPtr_ReadTypedPrimitive_Private_Object_XmlQualifiedName_Boolean_0;

		// Token: 0x04001369 RID: 4969
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlNode_Protected_XmlNode_Boolean_0;

		// Token: 0x0400136A RID: 4970
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlDocument_Protected_XmlDocument_Boolean_0;

		// Token: 0x0400136B RID: 4971
		private static readonly IntPtr NativeMethodInfoPtr_ShrinkArray_Protected_Array_Array_Int32_Type_Boolean_0;

		// Token: 0x0400136C RID: 4972
		private static readonly IntPtr NativeMethodInfoPtr_ToXmlQualifiedName_Protected_XmlQualifiedName_String_0;

		// Token: 0x0400136D RID: 4973
		private static readonly IntPtr NativeMethodInfoPtr_UnknownAttribute_Protected_Void_Object_XmlAttribute_String_0;

		// Token: 0x0400136E RID: 4974
		private static readonly IntPtr NativeMethodInfoPtr_UnknownElement_Protected_Void_Object_XmlElement_String_0;

		// Token: 0x0400136F RID: 4975
		private static readonly IntPtr NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_0;

		// Token: 0x04001370 RID: 4976
		private static readonly IntPtr NativeMethodInfoPtr_UnknownNode_Protected_Void_Object_String_0;

		// Token: 0x04001371 RID: 4977
		private static readonly IntPtr NativeMethodInfoPtr_OnUnknownNode_Private_Void_XmlNode_Object_String_0;

		// Token: 0x04001372 RID: 4978
		private static readonly IntPtr NativeMethodInfoPtr_UnreferencedObject_Protected_Void_String_Object_0;

		// Token: 0x02000126 RID: 294
		public class WriteCallbackInfo : Object
		{
			// Token: 0x06001785 RID: 6021 RVA: 0x00082DF4 File Offset: 0x00080FF4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WriteCallbackInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.WriteCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001786 RID: 6022 RVA: 0x00082E40 File Offset: 0x00081040
			// Note: this type is marked as 'beforefieldinit'.
			static WriteCallbackInfo()
			{
				Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "WriteCallbackInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr);
				XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr, "Type");
				XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr, "TypeName");
				XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr, "TypeNs");
				XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr, "Callback");
				XmlSerializationReader.WriteCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.WriteCallbackInfo>.NativeClassPtr, 100666633);
			}

			// Token: 0x06001787 RID: 6023 RVA: 0x000021EC File Offset: 0x000003EC
			public WriteCallbackInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000794 RID: 1940
			// (get) Token: 0x06001788 RID: 6024 RVA: 0x00082ED0 File Offset: 0x000810D0
			// (set) Token: 0x06001789 RID: 6025 RVA: 0x00082F04 File Offset: 0x00081104
			public unsafe Type Type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000795 RID: 1941
			// (get) Token: 0x0600178A RID: 6026 RVA: 0x00082F2C File Offset: 0x0008112C
			// (set) Token: 0x0600178B RID: 6027 RVA: 0x00082F55 File Offset: 0x00081155
			public unsafe string TypeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000796 RID: 1942
			// (get) Token: 0x0600178C RID: 6028 RVA: 0x00082F7C File Offset: 0x0008117C
			// (set) Token: 0x0600178D RID: 6029 RVA: 0x00082FA5 File Offset: 0x000811A5
			public unsafe string TypeNs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeNs);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_TypeNs), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000797 RID: 1943
			// (get) Token: 0x0600178E RID: 6030 RVA: 0x00082FCC File Offset: 0x000811CC
			// (set) Token: 0x0600178F RID: 6031 RVA: 0x00083000 File Offset: 0x00081200
			public unsafe XmlSerializationReadCallback Callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializationReadCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.WriteCallbackInfo.NativeFieldInfoPtr_Callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001373 RID: 4979
			private static readonly IntPtr NativeFieldInfoPtr_Type;

			// Token: 0x04001374 RID: 4980
			private static readonly IntPtr NativeFieldInfoPtr_TypeName;

			// Token: 0x04001375 RID: 4981
			private static readonly IntPtr NativeFieldInfoPtr_TypeNs;

			// Token: 0x04001376 RID: 4982
			private static readonly IntPtr NativeFieldInfoPtr_Callback;

			// Token: 0x04001377 RID: 4983
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000127 RID: 295
		public class CollectionFixup : Object
		{
			// Token: 0x06001790 RID: 6032 RVA: 0x00083028 File Offset: 0x00081228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517827, XrefRangeEnd = 517831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CollectionFixup(Object collection, XmlSerializationCollectionFixupCallback callback, string id)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr__ctor_Internal_Void_Object_XmlSerializationCollectionFixupCallback_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700079C RID: 1948
			// (get) Token: 0x06001791 RID: 6033 RVA: 0x000830BC File Offset: 0x000812BC
			public unsafe XmlSerializationCollectionFixupCallback Callback
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationCollectionFixupCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationCollectionFixupCallback>(intPtr3) : null;
				}
			}

			// Token: 0x1700079D RID: 1949
			// (get) Token: 0x06001792 RID: 6034 RVA: 0x00083114 File Offset: 0x00081314
			public unsafe Object Collection
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Collection_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x1700079E RID: 1950
			// (get) Token: 0x06001793 RID: 6035 RVA: 0x0008316C File Offset: 0x0008136C
			public unsafe Object Id
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Id_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x1700079F RID: 1951
			// (get) Token: 0x06001794 RID: 6036 RVA: 0x000831C4 File Offset: 0x000813C4
			// (set) Token: 0x06001795 RID: 6037 RVA: 0x0008321C File Offset: 0x0008141C
			public unsafe Object CollectionItems
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_CollectionItems_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_set_CollectionItems_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06001796 RID: 6038 RVA: 0x00083278 File Offset: 0x00081478
			// Note: this type is marked as 'beforefieldinit'.
			static CollectionFixup()
			{
				Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "CollectionFixup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr);
				XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, "callback");
				XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, "collection");
				XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collectionItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, "collectionItems");
				XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, "id");
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr__ctor_Internal_Void_Object_XmlSerializationCollectionFixupCallback_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666634);
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationCollectionFixupCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666635);
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Collection_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666636);
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_Id_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666637);
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_get_CollectionItems_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666638);
				XmlSerializationReader.CollectionFixup.NativeMethodInfoPtr_set_CollectionItems_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionFixup>.NativeClassPtr, 100666639);
			}

			// Token: 0x06001797 RID: 6039 RVA: 0x000021EC File Offset: 0x000003EC
			public CollectionFixup(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000798 RID: 1944
			// (get) Token: 0x06001798 RID: 6040 RVA: 0x0008336C File Offset: 0x0008156C
			// (set) Token: 0x06001799 RID: 6041 RVA: 0x000833A0 File Offset: 0x000815A0
			public unsafe XmlSerializationCollectionFixupCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializationCollectionFixupCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000799 RID: 1945
			// (get) Token: 0x0600179A RID: 6042 RVA: 0x000833C8 File Offset: 0x000815C8
			// (set) Token: 0x0600179B RID: 6043 RVA: 0x000833FC File Offset: 0x000815FC
			public unsafe Object collection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collection);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collection), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700079A RID: 1946
			// (get) Token: 0x0600179C RID: 6044 RVA: 0x00083424 File Offset: 0x00081624
			// (set) Token: 0x0600179D RID: 6045 RVA: 0x00083458 File Offset: 0x00081658
			public unsafe Object collectionItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collectionItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_collectionItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700079B RID: 1947
			// (get) Token: 0x0600179E RID: 6046 RVA: 0x00083480 File Offset: 0x00081680
			// (set) Token: 0x0600179F RID: 6047 RVA: 0x000834A9 File Offset: 0x000816A9
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionFixup.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001378 RID: 4984
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04001379 RID: 4985
			private static readonly IntPtr NativeFieldInfoPtr_collection;

			// Token: 0x0400137A RID: 4986
			private static readonly IntPtr NativeFieldInfoPtr_collectionItems;

			// Token: 0x0400137B RID: 4987
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400137C RID: 4988
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_XmlSerializationCollectionFixupCallback_String_0;

			// Token: 0x0400137D RID: 4989
			private static readonly IntPtr NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationCollectionFixupCallback_0;

			// Token: 0x0400137E RID: 4990
			private static readonly IntPtr NativeMethodInfoPtr_get_Collection_Public_get_Object_0;

			// Token: 0x0400137F RID: 4991
			private static readonly IntPtr NativeMethodInfoPtr_get_Id_Internal_get_Object_0;

			// Token: 0x04001380 RID: 4992
			private static readonly IntPtr NativeMethodInfoPtr_get_CollectionItems_Public_get_Object_0;

			// Token: 0x04001381 RID: 4993
			private static readonly IntPtr NativeMethodInfoPtr_set_CollectionItems_Internal_set_Void_Object_0;
		}

		// Token: 0x02000128 RID: 296
		public class Fixup : Object
		{
			// Token: 0x060017A0 RID: 6048 RVA: 0x000834D0 File Offset: 0x000816D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 517831, XrefRangeEnd = 517838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Fixup(Object o, XmlSerializationFixupCallback callback, int count)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.Fixup.NativeMethodInfoPtr__ctor_Public_Void_Object_XmlSerializationFixupCallback_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170007A3 RID: 1955
			// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00083560 File Offset: 0x00081760
			public unsafe XmlSerializationFixupCallback Callback
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationFixupCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSerializationFixupCallback>(intPtr3) : null;
				}
			}

			// Token: 0x170007A4 RID: 1956
			// (get) Token: 0x060017A2 RID: 6050 RVA: 0x000835B8 File Offset: 0x000817B8
			public unsafe Il2CppStringArray Ids
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Ids_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
				}
			}

			// Token: 0x170007A5 RID: 1957
			// (get) Token: 0x060017A3 RID: 6051 RVA: 0x00083610 File Offset: 0x00081810
			public unsafe Object Source
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Source_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060017A4 RID: 6052 RVA: 0x00083668 File Offset: 0x00081868
			// Note: this type is marked as 'beforefieldinit'.
			static Fixup()
			{
				Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "Fixup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr);
				XmlSerializationReader.Fixup.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, "source");
				XmlSerializationReader.Fixup.NativeFieldInfoPtr_ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, "ids");
				XmlSerializationReader.Fixup.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, "callback");
				XmlSerializationReader.Fixup.NativeMethodInfoPtr__ctor_Public_Void_Object_XmlSerializationFixupCallback_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, 100666640);
				XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationFixupCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, 100666641);
				XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Ids_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, 100666642);
				XmlSerializationReader.Fixup.NativeMethodInfoPtr_get_Source_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.Fixup>.NativeClassPtr, 100666643);
			}

			// Token: 0x060017A5 RID: 6053 RVA: 0x000021EC File Offset: 0x000003EC
			public Fixup(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A0 RID: 1952
			// (get) Token: 0x060017A6 RID: 6054 RVA: 0x00083720 File Offset: 0x00081920
			// (set) Token: 0x060017A7 RID: 6055 RVA: 0x00083754 File Offset: 0x00081954
			public unsafe Object source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007A1 RID: 1953
			// (get) Token: 0x060017A8 RID: 6056 RVA: 0x0008377C File Offset: 0x0008197C
			// (set) Token: 0x060017A9 RID: 6057 RVA: 0x000837B0 File Offset: 0x000819B0
			public unsafe Il2CppStringArray ids
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_ids);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_ids), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007A2 RID: 1954
			// (get) Token: 0x060017AA RID: 6058 RVA: 0x000837D8 File Offset: 0x000819D8
			// (set) Token: 0x060017AB RID: 6059 RVA: 0x0008380C File Offset: 0x00081A0C
			public unsafe XmlSerializationFixupCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializationFixupCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.Fixup.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001382 RID: 4994
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x04001383 RID: 4995
			private static readonly IntPtr NativeFieldInfoPtr_ids;

			// Token: 0x04001384 RID: 4996
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04001385 RID: 4997
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_XmlSerializationFixupCallback_Int32_0;

			// Token: 0x04001386 RID: 4998
			private static readonly IntPtr NativeMethodInfoPtr_get_Callback_Public_get_XmlSerializationFixupCallback_0;

			// Token: 0x04001387 RID: 4999
			private static readonly IntPtr NativeMethodInfoPtr_get_Ids_Public_get_Il2CppStringArray_0;

			// Token: 0x04001388 RID: 5000
			private static readonly IntPtr NativeMethodInfoPtr_get_Source_Public_get_Object_0;
		}

		// Token: 0x02000129 RID: 297
		public class CollectionItemFixup : Object
		{
			// Token: 0x060017AC RID: 6060 RVA: 0x00083834 File Offset: 0x00081A34
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 506592, RefRangeEnd = 506610, XrefRangeStart = 506592, XrefRangeEnd = 506610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CollectionItemFixup(Array list, int index, string id)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr__ctor_Public_Void_Array_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170007A9 RID: 1961
			// (get) Token: 0x060017AD RID: 6061 RVA: 0x000838C4 File Offset: 0x00081AC4
			public unsafe Array Collection
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Collection_Public_get_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
				}
			}

			// Token: 0x170007AA RID: 1962
			// (get) Token: 0x060017AE RID: 6062 RVA: 0x0008391C File Offset: 0x00081B1C
			public unsafe int Index
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Index_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170007AB RID: 1963
			// (get) Token: 0x060017AF RID: 6063 RVA: 0x0008396C File Offset: 0x00081B6C
			public unsafe string Id
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060017B0 RID: 6064 RVA: 0x000839B8 File Offset: 0x00081BB8
			// Note: this type is marked as 'beforefieldinit'.
			static CollectionItemFixup()
			{
				Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReader>.NativeClassPtr, "CollectionItemFixup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr);
				XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, "list");
				XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, "index");
				XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, "id");
				XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr__ctor_Public_Void_Array_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, 100666644);
				XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Collection_Public_get_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, 100666645);
				XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, 100666646);
				XmlSerializationReader.CollectionItemFixup.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReader.CollectionItemFixup>.NativeClassPtr, 100666647);
			}

			// Token: 0x060017B1 RID: 6065 RVA: 0x000021EC File Offset: 0x000003EC
			public CollectionItemFixup(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007A6 RID: 1958
			// (get) Token: 0x060017B2 RID: 6066 RVA: 0x00083A70 File Offset: 0x00081C70
			// (set) Token: 0x060017B3 RID: 6067 RVA: 0x00083AA4 File Offset: 0x00081CA4
			public unsafe Array list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007A7 RID: 1959
			// (get) Token: 0x060017B4 RID: 6068 RVA: 0x00083ACC File Offset: 0x00081CCC
			// (set) Token: 0x060017B5 RID: 6069 RVA: 0x00083AF4 File Offset: 0x00081CF4
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170007A8 RID: 1960
			// (get) Token: 0x060017B6 RID: 6070 RVA: 0x00083B18 File Offset: 0x00081D18
			// (set) Token: 0x060017B7 RID: 6071 RVA: 0x00083B41 File Offset: 0x00081D41
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReader.CollectionItemFixup.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04001389 RID: 5001
			private static readonly IntPtr NativeFieldInfoPtr_list;

			// Token: 0x0400138A RID: 5002
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x0400138B RID: 5003
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400138C RID: 5004
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Array_Int32_String_0;

			// Token: 0x0400138D RID: 5005
			private static readonly IntPtr NativeMethodInfoPtr_get_Collection_Public_get_Array_0;

			// Token: 0x0400138E RID: 5006
			private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_get_Int32_0;

			// Token: 0x0400138F RID: 5007
			private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;
		}
	}
}
