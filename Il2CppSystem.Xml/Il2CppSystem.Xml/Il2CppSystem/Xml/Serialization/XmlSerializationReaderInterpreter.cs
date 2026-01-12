using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200012A RID: 298
	public class XmlSerializationReaderInterpreter : XmlSerializationReader
	{
		// Token: 0x060017B8 RID: 6072 RVA: 0x00083B68 File Offset: 0x00081D68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518451, RefRangeEnd = 518453, XrefRangeStart = 518449, XrefRangeEnd = 518451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationReaderInterpreter(XmlMapping typeMap)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr__ctor_Public_Void_XmlMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x00083BCC File Offset: 0x00081DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518453, XrefRangeEnd = 518484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitCallbacks_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x00083C1C File Offset: 0x00081E1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitIDs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitIDs_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x00083C6C File Offset: 0x00081E6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518490, RefRangeEnd = 518491, XrefRangeStart = 518484, XrefRangeEnd = 518490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadRoot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadRoot_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x00083CC4 File Offset: 0x00081EC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518498, RefRangeEnd = 518499, XrefRangeStart = 518491, XrefRangeEnd = 518498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadEncodedObject(XmlTypeMapping typeMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadEncodedObject_Private_Object_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00083D34 File Offset: 0x00081F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518499, XrefRangeEnd = 518510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ReadMessage(XmlMembersMapping typeMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadMessage_Protected_Virtual_New_Object_XmlMembersMapping_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00083DAC File Offset: 0x00081FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518510, XrefRangeEnd = 518512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadRoot(XmlTypeMapping rootMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootMap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadRoot_Private_Object_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00083E1C File Offset: 0x0008201C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518512, XrefRangeEnd = 518521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ReadObject(XmlTypeMapping typeMap, bool isNullable, bool checkType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadObject_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00083EBC File Offset: 0x000820BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518521, XrefRangeEnd = 518540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ReadClassInstance(XmlTypeMapping typeMap, bool isNullable, bool checkType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadClassInstance_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00083F5C File Offset: 0x0008215C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518540, XrefRangeEnd = 518543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReadClassInstanceMembers(XmlTypeMapping typeMap, Object ob)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadClassInstanceMembers_Protected_Virtual_New_Void_XmlTypeMapping_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x00083FD8 File Offset: 0x000821D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518597, RefRangeEnd = 518598, XrefRangeStart = 518543, XrefRangeEnd = 518597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadAttributeMembers(ClassMap map, Object ob, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadAttributeMembers_Private_Void_ClassMap_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0008405C File Offset: 0x0008225C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518629, RefRangeEnd = 518631, XrefRangeStart = 518598, XrefRangeEnd = 518629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadMembers(ClassMap map, Object ob, bool isValueList, bool readBySoapOrder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readBySoapOrder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadMembers_Private_Void_ClassMap_Object_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x000840F4 File Offset: 0x000822F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518653, RefRangeEnd = 518654, XrefRangeStart = 518631, XrefRangeEnd = 518653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetListMembersDefaults(ClassMap map, Object ob, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetListMembersDefaults_Private_Void_ClassMap_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00084178 File Offset: 0x00082378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518697, RefRangeEnd = 518698, XrefRangeStart = 518654, XrefRangeEnd = 518697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupMembers(ClassMap map, Object obfixup, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obfixup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_FixupMembers_Internal_Void_ClassMap_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x000841FC File Offset: 0x000823FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ProcessUnknownAttribute(Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ProcessUnknownAttribute_Protected_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00084260 File Offset: 0x00082460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ProcessUnknownElement(Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ProcessUnknownElement_Protected_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x000842C4 File Offset: 0x000824C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518698, XrefRangeEnd = 518700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsReadOnly(XmlTypeMapMember member, TypeData memType, Object ob, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_IsReadOnly_Private_Boolean_XmlTypeMapMember_TypeData_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00084370 File Offset: 0x00082570
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 518715, RefRangeEnd = 518719, XrefRangeStart = 518700, XrefRangeEnd = 518715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMemberValue(XmlTypeMapMember member, Object ob, Object value, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetMemberValue_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0008440C File Offset: 0x0008260C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518719, XrefRangeEnd = 518725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMemberValueFromAttr(XmlTypeMapMember member, Object ob, Object value, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetMemberValueFromAttr_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000844A8 File Offset: 0x000826A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 518731, RefRangeEnd = 518733, XrefRangeStart = 518725, XrefRangeEnd = 518731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetMemberValue(XmlTypeMapMember member, Object ob, bool isValueList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ob);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetMemberValue_Private_Object_XmlTypeMapMember_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00084540 File Offset: 0x00082740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518733, XrefRangeEnd = 518737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadObjectElement(XmlTypeMapElementInfo elem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadObjectElement_Private_Object_XmlTypeMapElementInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000845B0 File Offset: 0x000827B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518748, RefRangeEnd = 518749, XrefRangeStart = 518737, XrefRangeEnd = 518748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadPrimitiveValue(XmlTypeMapElementInfo elem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadPrimitiveValue_Private_Object_XmlTypeMapElementInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x00084620 File Offset: 0x00082820
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 518760, RefRangeEnd = 518763, XrefRangeStart = 518749, XrefRangeEnd = 518760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValueFromXmlString(string value, TypeData typeData, XmlTypeMapping typeMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetValueFromXmlString_Private_Object_String_TypeData_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000846C0 File Offset: 0x000828C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518769, RefRangeEnd = 518770, XrefRangeStart = 518763, XrefRangeEnd = 518769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadListElement(XmlTypeMapping typeMap, bool isNullable, Object list, bool canCreateInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canCreateInstance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadListElement_Private_Object_XmlTypeMapping_Boolean_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0008476C File Offset: 0x0008296C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518770, XrefRangeEnd = 518785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadListString(XmlTypeMapping typeMap, string values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadListString_Private_Object_XmlTypeMapping_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000847F4 File Offset: 0x000829F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518807, RefRangeEnd = 518808, XrefRangeStart = 518785, XrefRangeEnd = 518807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddListValue(TypeData listType, ref Object list, int index, Object value, bool canCreateInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canCreateInstance;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_AddListValue_Private_Void_TypeData_byref_Object_Int32_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			list = ((intPtr4 == 0) ? null : new Object(intPtr4));
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000848C4 File Offset: 0x00082AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518808, XrefRangeEnd = 518809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateInstance(Type type, bool nonPublic)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonPublic;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x00084938 File Offset: 0x00082B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518809, XrefRangeEnd = 518814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateInstance(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateInstance_Private_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000849A8 File Offset: 0x00082BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518814, XrefRangeEnd = 518820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateList(Type listType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateList_Private_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x00084A18 File Offset: 0x00082C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518825, RefRangeEnd = 518826, XrefRangeStart = 518820, XrefRangeEnd = 518825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InitializeList(TypeData listType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitializeList_Private_Object_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x00084A88 File Offset: 0x00082C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518826, XrefRangeEnd = 518827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillList(Object list, Object items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_FillList_Private_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00084AFC File Offset: 0x00082CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518862, RefRangeEnd = 518863, XrefRangeStart = 518827, XrefRangeEnd = 518862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyEnumerableList(Object source, Object dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CopyEnumerableList_Private_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00084B70 File Offset: 0x00082D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518863, XrefRangeEnd = 518865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadXmlNodeElement(XmlTypeMapping typeMap, bool isNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlNodeElement_Private_Object_XmlTypeMapping_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x00084BF0 File Offset: 0x00082DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518873, RefRangeEnd = 518874, XrefRangeStart = 518865, XrefRangeEnd = 518873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadXmlNode(TypeData type, bool wrapped)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wrapped;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlNode_Private_Object_TypeData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00084C70 File Offset: 0x00082E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518874, XrefRangeEnd = 518884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadPrimitiveElement(XmlTypeMapping typeMap, bool isNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadPrimitiveElement_Private_Object_XmlTypeMapping_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00084CF0 File Offset: 0x00082EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518884, XrefRangeEnd = 518886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadEnumElement(XmlTypeMapping typeMap, bool isNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadEnumElement_Private_Object_XmlTypeMapping_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00084D70 File Offset: 0x00082F70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 518894, RefRangeEnd = 518895, XrefRangeStart = 518886, XrefRangeEnd = 518894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetEnumValue(XmlTypeMapping typeMap, string val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetEnumValue_Private_Object_XmlTypeMapping_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00084DF8 File Offset: 0x00082FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518895, XrefRangeEnd = 518899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadXmlSerializableElement(XmlTypeMapping typeMap, bool isNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlSerializableElement_Private_Object_XmlTypeMapping_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00084E78 File Offset: 0x00083078
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationReaderInterpreter()
		{
			Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationReaderInterpreter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr);
			XmlSerializationReaderInterpreter.NativeFieldInfoPtr__typeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "_typeMap");
			XmlSerializationReaderInterpreter.NativeFieldInfoPtr__format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "_format");
			XmlSerializationReaderInterpreter.NativeFieldInfoPtr_AnyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "AnyType");
			XmlSerializationReaderInterpreter.NativeFieldInfoPtr_empty_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "empty_array");
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr__ctor_Public_Void_XmlMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666648);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitCallbacks_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666649);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitIDs_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666650);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadRoot_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666651);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadEncodedObject_Private_Object_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666652);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadMessage_Protected_Virtual_New_Object_XmlMembersMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666653);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadRoot_Private_Object_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666654);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadObject_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666655);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadClassInstance_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666656);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadClassInstanceMembers_Protected_Virtual_New_Void_XmlTypeMapping_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666657);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadAttributeMembers_Private_Void_ClassMap_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666658);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadMembers_Private_Void_ClassMap_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666659);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetListMembersDefaults_Private_Void_ClassMap_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666660);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_FixupMembers_Internal_Void_ClassMap_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666661);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ProcessUnknownAttribute_Protected_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666662);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ProcessUnknownElement_Protected_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666663);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_IsReadOnly_Private_Boolean_XmlTypeMapMember_TypeData_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666664);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetMemberValue_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666665);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_SetMemberValueFromAttr_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666666);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetMemberValue_Private_Object_XmlTypeMapMember_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666667);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadObjectElement_Private_Object_XmlTypeMapElementInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666668);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadPrimitiveValue_Private_Object_XmlTypeMapElementInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666669);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetValueFromXmlString_Private_Object_String_TypeData_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666670);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadListElement_Private_Object_XmlTypeMapping_Boolean_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666671);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadListString_Private_Object_XmlTypeMapping_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666672);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_AddListValue_Private_Void_TypeData_byref_Object_Int32_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666673);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666674);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateInstance_Private_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666675);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CreateList_Private_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666676);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_InitializeList_Private_Object_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666677);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_FillList_Private_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666678);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_CopyEnumerableList_Private_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666679);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlNodeElement_Private_Object_XmlTypeMapping_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666680);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlNode_Private_Object_TypeData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666681);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadPrimitiveElement_Private_Object_XmlTypeMapping_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666682);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadEnumElement_Private_Object_XmlTypeMapping_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666683);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_GetEnumValue_Private_Object_XmlTypeMapping_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666684);
			XmlSerializationReaderInterpreter.NativeMethodInfoPtr_ReadXmlSerializableElement_Private_Object_XmlTypeMapping_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, 100666685);
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x000851F0 File Offset: 0x000833F0
		public XmlSerializationReaderInterpreter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x000851FC File Offset: 0x000833FC
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x00085230 File Offset: 0x00083430
		public unsafe XmlMapping _typeMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.NativeFieldInfoPtr__typeMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.NativeFieldInfoPtr__typeMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x00085258 File Offset: 0x00083458
		// (set) Token: 0x060017E3 RID: 6115 RVA: 0x00085280 File Offset: 0x00083480
		public unsafe SerializationFormat _format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.NativeFieldInfoPtr__format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.NativeFieldInfoPtr__format)) = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x000852A4 File Offset: 0x000834A4
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x000852CF File Offset: 0x000834CF
		public unsafe static XmlQualifiedName AnyType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializationReaderInterpreter.NativeFieldInfoPtr_AnyType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializationReaderInterpreter.NativeFieldInfoPtr_AnyType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x000852E4 File Offset: 0x000834E4
		// (set) Token: 0x060017E7 RID: 6119 RVA: 0x0008530F File Offset: 0x0008350F
		public unsafe static Il2CppReferenceArray<Object> empty_array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSerializationReaderInterpreter.NativeFieldInfoPtr_empty_array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSerializationReaderInterpreter.NativeFieldInfoPtr_empty_array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001390 RID: 5008
		private static readonly IntPtr NativeFieldInfoPtr__typeMap;

		// Token: 0x04001391 RID: 5009
		private static readonly IntPtr NativeFieldInfoPtr__format;

		// Token: 0x04001392 RID: 5010
		private static readonly IntPtr NativeFieldInfoPtr_AnyType;

		// Token: 0x04001393 RID: 5011
		private static readonly IntPtr NativeFieldInfoPtr_empty_array;

		// Token: 0x04001394 RID: 5012
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlMapping_0;

		// Token: 0x04001395 RID: 5013
		private static readonly IntPtr NativeMethodInfoPtr_InitCallbacks_Protected_Virtual_Void_0;

		// Token: 0x04001396 RID: 5014
		private static readonly IntPtr NativeMethodInfoPtr_InitIDs_Protected_Virtual_Void_0;

		// Token: 0x04001397 RID: 5015
		private static readonly IntPtr NativeMethodInfoPtr_ReadRoot_Public_Object_0;

		// Token: 0x04001398 RID: 5016
		private static readonly IntPtr NativeMethodInfoPtr_ReadEncodedObject_Private_Object_XmlTypeMapping_0;

		// Token: 0x04001399 RID: 5017
		private static readonly IntPtr NativeMethodInfoPtr_ReadMessage_Protected_Virtual_New_Object_XmlMembersMapping_0;

		// Token: 0x0400139A RID: 5018
		private static readonly IntPtr NativeMethodInfoPtr_ReadRoot_Private_Object_XmlTypeMapping_0;

		// Token: 0x0400139B RID: 5019
		private static readonly IntPtr NativeMethodInfoPtr_ReadObject_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0;

		// Token: 0x0400139C RID: 5020
		private static readonly IntPtr NativeMethodInfoPtr_ReadClassInstance_Protected_Virtual_New_Object_XmlTypeMapping_Boolean_Boolean_0;

		// Token: 0x0400139D RID: 5021
		private static readonly IntPtr NativeMethodInfoPtr_ReadClassInstanceMembers_Protected_Virtual_New_Void_XmlTypeMapping_Object_0;

		// Token: 0x0400139E RID: 5022
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttributeMembers_Private_Void_ClassMap_Object_Boolean_0;

		// Token: 0x0400139F RID: 5023
		private static readonly IntPtr NativeMethodInfoPtr_ReadMembers_Private_Void_ClassMap_Object_Boolean_Boolean_0;

		// Token: 0x040013A0 RID: 5024
		private static readonly IntPtr NativeMethodInfoPtr_SetListMembersDefaults_Private_Void_ClassMap_Object_Boolean_0;

		// Token: 0x040013A1 RID: 5025
		private static readonly IntPtr NativeMethodInfoPtr_FixupMembers_Internal_Void_ClassMap_Object_Boolean_0;

		// Token: 0x040013A2 RID: 5026
		private static readonly IntPtr NativeMethodInfoPtr_ProcessUnknownAttribute_Protected_Virtual_New_Void_Object_0;

		// Token: 0x040013A3 RID: 5027
		private static readonly IntPtr NativeMethodInfoPtr_ProcessUnknownElement_Protected_Virtual_New_Void_Object_0;

		// Token: 0x040013A4 RID: 5028
		private static readonly IntPtr NativeMethodInfoPtr_IsReadOnly_Private_Boolean_XmlTypeMapMember_TypeData_Object_Boolean_0;

		// Token: 0x040013A5 RID: 5029
		private static readonly IntPtr NativeMethodInfoPtr_SetMemberValue_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0;

		// Token: 0x040013A6 RID: 5030
		private static readonly IntPtr NativeMethodInfoPtr_SetMemberValueFromAttr_Private_Void_XmlTypeMapMember_Object_Object_Boolean_0;

		// Token: 0x040013A7 RID: 5031
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberValue_Private_Object_XmlTypeMapMember_Object_Boolean_0;

		// Token: 0x040013A8 RID: 5032
		private static readonly IntPtr NativeMethodInfoPtr_ReadObjectElement_Private_Object_XmlTypeMapElementInfo_0;

		// Token: 0x040013A9 RID: 5033
		private static readonly IntPtr NativeMethodInfoPtr_ReadPrimitiveValue_Private_Object_XmlTypeMapElementInfo_0;

		// Token: 0x040013AA RID: 5034
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromXmlString_Private_Object_String_TypeData_XmlTypeMapping_0;

		// Token: 0x040013AB RID: 5035
		private static readonly IntPtr NativeMethodInfoPtr_ReadListElement_Private_Object_XmlTypeMapping_Boolean_Object_Boolean_0;

		// Token: 0x040013AC RID: 5036
		private static readonly IntPtr NativeMethodInfoPtr_ReadListString_Private_Object_XmlTypeMapping_String_0;

		// Token: 0x040013AD RID: 5037
		private static readonly IntPtr NativeMethodInfoPtr_AddListValue_Private_Void_TypeData_byref_Object_Int32_Object_Boolean_0;

		// Token: 0x040013AE RID: 5038
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Private_Static_Object_Type_Boolean_0;

		// Token: 0x040013AF RID: 5039
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Private_Object_Type_0;

		// Token: 0x040013B0 RID: 5040
		private static readonly IntPtr NativeMethodInfoPtr_CreateList_Private_Object_Type_0;

		// Token: 0x040013B1 RID: 5041
		private static readonly IntPtr NativeMethodInfoPtr_InitializeList_Private_Object_TypeData_0;

		// Token: 0x040013B2 RID: 5042
		private static readonly IntPtr NativeMethodInfoPtr_FillList_Private_Void_Object_Object_0;

		// Token: 0x040013B3 RID: 5043
		private static readonly IntPtr NativeMethodInfoPtr_CopyEnumerableList_Private_Void_Object_Object_0;

		// Token: 0x040013B4 RID: 5044
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlNodeElement_Private_Object_XmlTypeMapping_Boolean_0;

		// Token: 0x040013B5 RID: 5045
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlNode_Private_Object_TypeData_Boolean_0;

		// Token: 0x040013B6 RID: 5046
		private static readonly IntPtr NativeMethodInfoPtr_ReadPrimitiveElement_Private_Object_XmlTypeMapping_Boolean_0;

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeMethodInfoPtr_ReadEnumElement_Private_Object_XmlTypeMapping_Boolean_0;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumValue_Private_Object_XmlTypeMapping_String_0;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSerializableElement_Private_Object_XmlTypeMapping_Boolean_0;

		// Token: 0x0200012B RID: 299
		public class FixupCallbackInfo : Object
		{
			// Token: 0x060017E8 RID: 6120 RVA: 0x00085324 File Offset: 0x00083524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518445, XrefRangeEnd = 518448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FixupCallbackInfo(XmlSerializationReaderInterpreter sri, ClassMap map, bool isValueList)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sri);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(map);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isValueList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_ClassMap_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060017E9 RID: 6121 RVA: 0x000853B4 File Offset: 0x000835B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 518448, XrefRangeEnd = 518449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void FixupMembers(Object fixup)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeMethodInfoPtr_FixupMembers_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060017EA RID: 6122 RVA: 0x00085410 File Offset: 0x00083610
			// Note: this type is marked as 'beforefieldinit'.
			static FixupCallbackInfo()
			{
				Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "FixupCallbackInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr);
				XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__sri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr, "_sri");
				XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr, "_map");
				XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__isValueList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr, "_isValueList");
				XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_ClassMap_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr, 100666687);
				XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeMethodInfoPtr_FixupMembers_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.FixupCallbackInfo>.NativeClassPtr, 100666688);
			}

			// Token: 0x060017EB RID: 6123 RVA: 0x000021EC File Offset: 0x000003EC
			public FixupCallbackInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007B0 RID: 1968
			// (get) Token: 0x060017EC RID: 6124 RVA: 0x000854A0 File Offset: 0x000836A0
			// (set) Token: 0x060017ED RID: 6125 RVA: 0x000854D4 File Offset: 0x000836D4
			public unsafe XmlSerializationReaderInterpreter _sri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__sri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializationReaderInterpreter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__sri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007B1 RID: 1969
			// (get) Token: 0x060017EE RID: 6126 RVA: 0x000854FC File Offset: 0x000836FC
			// (set) Token: 0x060017EF RID: 6127 RVA: 0x00085530 File Offset: 0x00083730
			public unsafe ClassMap _map
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__map);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClassMap>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__map), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007B2 RID: 1970
			// (get) Token: 0x060017F0 RID: 6128 RVA: 0x00085558 File Offset: 0x00083758
			// (set) Token: 0x060017F1 RID: 6129 RVA: 0x00085580 File Offset: 0x00083780
			public unsafe bool _isValueList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__isValueList);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.FixupCallbackInfo.NativeFieldInfoPtr__isValueList)) = value;
				}
			}

			// Token: 0x040013BA RID: 5050
			private static readonly IntPtr NativeFieldInfoPtr__sri;

			// Token: 0x040013BB RID: 5051
			private static readonly IntPtr NativeFieldInfoPtr__map;

			// Token: 0x040013BC RID: 5052
			private static readonly IntPtr NativeFieldInfoPtr__isValueList;

			// Token: 0x040013BD RID: 5053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_ClassMap_Boolean_0;

			// Token: 0x040013BE RID: 5054
			private static readonly IntPtr NativeMethodInfoPtr_FixupMembers_Public_Void_Object_0;
		}

		// Token: 0x0200012C RID: 300
		public class ReaderCallbackInfo : Object
		{
			// Token: 0x060017F2 RID: 6130 RVA: 0x000855A4 File Offset: 0x000837A4
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReaderCallbackInfo(XmlSerializationReaderInterpreter sri, XmlTypeMapping typeMap)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sri);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeMap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_XmlTypeMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060017F3 RID: 6131 RVA: 0x00085620 File Offset: 0x00083820
			[CallerCount(0)]
			public unsafe Object ReadObject()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeMethodInfoPtr_ReadObject_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x060017F4 RID: 6132 RVA: 0x00085678 File Offset: 0x00083878
			// Note: this type is marked as 'beforefieldinit'.
			static ReaderCallbackInfo()
			{
				Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlSerializationReaderInterpreter>.NativeClassPtr, "ReaderCallbackInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr);
				XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__sri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr, "_sri");
				XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__typeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr, "_typeMap");
				XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_XmlTypeMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr, 100666689);
				XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeMethodInfoPtr_ReadObject_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReaderInterpreter.ReaderCallbackInfo>.NativeClassPtr, 100666690);
			}

			// Token: 0x060017F5 RID: 6133 RVA: 0x000021EC File Offset: 0x000003EC
			public ReaderCallbackInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007B3 RID: 1971
			// (get) Token: 0x060017F6 RID: 6134 RVA: 0x000856F4 File Offset: 0x000838F4
			// (set) Token: 0x060017F7 RID: 6135 RVA: 0x00085728 File Offset: 0x00083928
			public unsafe XmlSerializationReaderInterpreter _sri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__sri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSerializationReaderInterpreter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__sri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007B4 RID: 1972
			// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00085750 File Offset: 0x00083950
			// (set) Token: 0x060017F9 RID: 6137 RVA: 0x00085784 File Offset: 0x00083984
			public unsafe XmlTypeMapping _typeMap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__typeMap);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSerializationReaderInterpreter.ReaderCallbackInfo.NativeFieldInfoPtr__typeMap), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040013BF RID: 5055
			private static readonly IntPtr NativeFieldInfoPtr__sri;

			// Token: 0x040013C0 RID: 5056
			private static readonly IntPtr NativeFieldInfoPtr__typeMap;

			// Token: 0x040013C1 RID: 5057
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSerializationReaderInterpreter_XmlTypeMapping_0;

			// Token: 0x040013C2 RID: 5058
			private static readonly IntPtr NativeMethodInfoPtr_ReadObject_Internal_Object_0;
		}
	}
}
