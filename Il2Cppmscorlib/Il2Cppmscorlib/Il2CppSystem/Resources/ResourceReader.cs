using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.Serialization.Formatters.Binary;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005D4 RID: 1492
	public sealed class ResourceReader : Object
	{
		// Token: 0x0600458E RID: 17806 RVA: 0x00176078 File Offset: 0x00174278
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339491, RefRangeEnd = 1339493, XrefRangeStart = 1339474, XrefRangeEnd = 1339491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceReader(Stream stream, Dictionary<string, ResourceLocator> resCache)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resCache);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Dictionary_2_String_ResourceLocator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x001760F4 File Offset: 0x001742F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339499, RefRangeEnd = 1339501, XrefRangeStart = 1339493, XrefRangeEnd = 1339499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_Close_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x00176138 File Offset: 0x00174338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339501, XrefRangeEnd = 1339502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x0017617C File Offset: 0x0017437C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339502, XrefRangeEnd = 1339508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x001761D0 File Offset: 0x001743D0
		[CallerCount(0)]
		public unsafe static int ReadUnalignedI4(int* p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_ReadUnalignedI4_Internal_Static_Int32_ptr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x00176228 File Offset: 0x00174428
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1339518, RefRangeEnd = 1339521, XrefRangeStart = 1339508, XrefRangeEnd = 1339518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_SkipString_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x0017626C File Offset: 0x0017446C
		[CallerCount(0)]
		public unsafe int GetNameHash(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_GetNameHash_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x001762D0 File Offset: 0x001744D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339522, RefRangeEnd = 1339524, XrefRangeStart = 1339521, XrefRangeEnd = 1339522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNamePosition(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_GetNamePosition_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x00176334 File Offset: 0x00174534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339524, XrefRangeEnd = 1339529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x0017638C File Offset: 0x0017458C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionaryEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IDictionaryEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionaryEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x001763E4 File Offset: 0x001745E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339529, XrefRangeEnd = 1339534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceReader.ResourceEnumerator GetEnumeratorInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_GetEnumeratorInternal_Internal_ResourceEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceReader.ResourceEnumerator>(intPtr3) : null;
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x0017643C File Offset: 0x0017463C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339540, RefRangeEnd = 1339541, XrefRangeStart = 1339534, XrefRangeEnd = 1339540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindPosForResource(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_FindPosForResource_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x001764A4 File Offset: 0x001746A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339541, XrefRangeEnd = 1339553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CompareStringEqualsName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_CompareStringEqualsName_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x0017650C File Offset: 0x0017470C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1339574, RefRangeEnd = 1339577, XrefRangeStart = 1339553, XrefRangeEnd = 1339574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string AllocateStringForNameIndex(int index, out int dataOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dataOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_AllocateStringForNameIndex_Private_String_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x00176580 File Offset: 0x00174780
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1339587, RefRangeEnd = 1339589, XrefRangeStart = 1339577, XrefRangeEnd = 1339587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValueForNameIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_GetValueForNameIndex_Private_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x001765E8 File Offset: 0x001747E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339599, RefRangeEnd = 1339600, XrefRangeStart = 1339589, XrefRangeEnd = 1339599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LoadString(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_LoadString_Internal_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x00176648 File Offset: 0x00174848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339600, XrefRangeEnd = 1339601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object LoadObject(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x001766B0 File Offset: 0x001748B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339605, RefRangeEnd = 1339606, XrefRangeStart = 1339601, XrefRangeEnd = 1339605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object LoadObject(int pos, out ResourceTypeCode typeCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &typeCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_byref_ResourceTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060045A0 RID: 17824 RVA: 0x0017672C File Offset: 0x0017492C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1339607, RefRangeEnd = 1339611, XrefRangeStart = 1339606, XrefRangeEnd = 1339607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object LoadObjectV1(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_LoadObjectV1_Internal_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x00176794 File Offset: 0x00174994
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339720, RefRangeEnd = 1339721, XrefRangeStart = 1339611, XrefRangeEnd = 1339720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _LoadObjectV1(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr__LoadObjectV1_Private_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x001767FC File Offset: 0x001749FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1339722, RefRangeEnd = 1339727, XrefRangeStart = 1339721, XrefRangeEnd = 1339722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object LoadObjectV2(int pos, out ResourceTypeCode typeCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &typeCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_LoadObjectV2_Internal_Object_Int32_byref_ResourceTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x00176878 File Offset: 0x00174A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339750, RefRangeEnd = 1339751, XrefRangeStart = 1339727, XrefRangeEnd = 1339750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object _LoadObjectV2(int pos, out ResourceTypeCode typeCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &typeCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr__LoadObjectV2_Private_Object_Int32_byref_ResourceTypeCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x001768F4 File Offset: 0x00174AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339758, RefRangeEnd = 1339759, XrefRangeStart = 1339751, XrefRangeEnd = 1339758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object DeserializeObject(int typeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_DeserializeObject_Private_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x0017695C File Offset: 0x00174B5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339766, RefRangeEnd = 1339767, XrefRangeStart = 1339759, XrefRangeEnd = 1339766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_ReadResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x001769A0 File Offset: 0x00174BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339804, RefRangeEnd = 1339805, XrefRangeStart = 1339767, XrefRangeEnd = 1339804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _ReadResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr__ReadResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x001769E4 File Offset: 0x00174BE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1339822, RefRangeEnd = 1339825, XrefRangeStart = 1339805, XrefRangeEnd = 1339822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeType FindType(int typeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.NativeMethodInfoPtr_FindType_Private_RuntimeType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
			}
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x00176A4C File Offset: 0x00174C4C
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceReader()
		{
			Il2CppClassPointerStore<ResourceReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "ResourceReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr);
			ResourceReader.NativeFieldInfoPtr__store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_store");
			ResourceReader.NativeFieldInfoPtr__resCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_resCache");
			ResourceReader.NativeFieldInfoPtr__nameSectionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_nameSectionOffset");
			ResourceReader.NativeFieldInfoPtr__dataSectionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_dataSectionOffset");
			ResourceReader.NativeFieldInfoPtr__nameHashes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_nameHashes");
			ResourceReader.NativeFieldInfoPtr__nameHashesPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_nameHashesPtr");
			ResourceReader.NativeFieldInfoPtr__namePositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_namePositions");
			ResourceReader.NativeFieldInfoPtr__namePositionsPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_namePositionsPtr");
			ResourceReader.NativeFieldInfoPtr__typeTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_typeTable");
			ResourceReader.NativeFieldInfoPtr__typeNamePositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_typeNamePositions");
			ResourceReader.NativeFieldInfoPtr__objFormatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_objFormatter");
			ResourceReader.NativeFieldInfoPtr__numResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_numResources");
			ResourceReader.NativeFieldInfoPtr__ums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_ums");
			ResourceReader.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "_version");
			ResourceReader.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Dictionary_2_String_ResourceLocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672462);
			ResourceReader.NativeMethodInfoPtr_Close_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672463);
			ResourceReader.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672464);
			ResourceReader.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672465);
			ResourceReader.NativeMethodInfoPtr_ReadUnalignedI4_Internal_Static_Int32_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672466);
			ResourceReader.NativeMethodInfoPtr_SkipString_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672467);
			ResourceReader.NativeMethodInfoPtr_GetNameHash_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672468);
			ResourceReader.NativeMethodInfoPtr_GetNamePosition_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672469);
			ResourceReader.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672470);
			ResourceReader.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IDictionaryEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672471);
			ResourceReader.NativeMethodInfoPtr_GetEnumeratorInternal_Internal_ResourceEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672472);
			ResourceReader.NativeMethodInfoPtr_FindPosForResource_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672473);
			ResourceReader.NativeMethodInfoPtr_CompareStringEqualsName_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672474);
			ResourceReader.NativeMethodInfoPtr_AllocateStringForNameIndex_Private_String_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672475);
			ResourceReader.NativeMethodInfoPtr_GetValueForNameIndex_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672476);
			ResourceReader.NativeMethodInfoPtr_LoadString_Internal_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672477);
			ResourceReader.NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672478);
			ResourceReader.NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_byref_ResourceTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672479);
			ResourceReader.NativeMethodInfoPtr_LoadObjectV1_Internal_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672480);
			ResourceReader.NativeMethodInfoPtr__LoadObjectV1_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672481);
			ResourceReader.NativeMethodInfoPtr_LoadObjectV2_Internal_Object_Int32_byref_ResourceTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672482);
			ResourceReader.NativeMethodInfoPtr__LoadObjectV2_Private_Object_Int32_byref_ResourceTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672483);
			ResourceReader.NativeMethodInfoPtr_DeserializeObject_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672484);
			ResourceReader.NativeMethodInfoPtr_ReadResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672485);
			ResourceReader.NativeMethodInfoPtr__ReadResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672486);
			ResourceReader.NativeMethodInfoPtr_FindType_Private_RuntimeType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, 100672487);
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x0000215C File Offset: 0x0000035C
		public ResourceReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060045AA RID: 17834 RVA: 0x00176D9C File Offset: 0x00174F9C
		// (set) Token: 0x060045AB RID: 17835 RVA: 0x00176DD0 File Offset: 0x00174FD0
		public unsafe BinaryReader _store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060045AC RID: 17836 RVA: 0x00176DF8 File Offset: 0x00174FF8
		// (set) Token: 0x060045AD RID: 17837 RVA: 0x00176E2C File Offset: 0x0017502C
		public unsafe Dictionary<string, ResourceLocator> _resCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__resCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceLocator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__resCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x00176E54 File Offset: 0x00175054
		// (set) Token: 0x060045AF RID: 17839 RVA: 0x00176E7C File Offset: 0x0017507C
		public unsafe long _nameSectionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameSectionOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameSectionOffset)) = value;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x060045B0 RID: 17840 RVA: 0x00176EA0 File Offset: 0x001750A0
		// (set) Token: 0x060045B1 RID: 17841 RVA: 0x00176EC8 File Offset: 0x001750C8
		public unsafe long _dataSectionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__dataSectionOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__dataSectionOffset)) = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x00176EEC File Offset: 0x001750EC
		// (set) Token: 0x060045B3 RID: 17843 RVA: 0x00176F20 File Offset: 0x00175120
		public unsafe Il2CppStructArray<int> _nameHashes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameHashes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameHashes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060045B4 RID: 17844 RVA: 0x00176F48 File Offset: 0x00175148
		// (set) Token: 0x060045B5 RID: 17845 RVA: 0x00176F7C File Offset: 0x0017517C
		public unsafe int* _nameHashesPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameHashesPtr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<int*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__nameHashesPtr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060045B6 RID: 17846 RVA: 0x00176FA4 File Offset: 0x001751A4
		// (set) Token: 0x060045B7 RID: 17847 RVA: 0x00176FD8 File Offset: 0x001751D8
		public unsafe Il2CppStructArray<int> _namePositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__namePositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__namePositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060045B8 RID: 17848 RVA: 0x00177000 File Offset: 0x00175200
		// (set) Token: 0x060045B9 RID: 17849 RVA: 0x00177034 File Offset: 0x00175234
		public unsafe int* _namePositionsPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__namePositionsPtr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<int*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__namePositionsPtr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x0017705C File Offset: 0x0017525C
		// (set) Token: 0x060045BB RID: 17851 RVA: 0x00177090 File Offset: 0x00175290
		public unsafe Il2CppReferenceArray<RuntimeType> _typeTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__typeTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RuntimeType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__typeTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060045BC RID: 17852 RVA: 0x001770B8 File Offset: 0x001752B8
		// (set) Token: 0x060045BD RID: 17853 RVA: 0x001770EC File Offset: 0x001752EC
		public unsafe Il2CppStructArray<int> _typeNamePositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__typeNamePositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__typeNamePositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x060045BE RID: 17854 RVA: 0x00177114 File Offset: 0x00175314
		// (set) Token: 0x060045BF RID: 17855 RVA: 0x00177148 File Offset: 0x00175348
		public unsafe BinaryFormatter _objFormatter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__objFormatter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryFormatter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__objFormatter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x060045C0 RID: 17856 RVA: 0x00177170 File Offset: 0x00175370
		// (set) Token: 0x060045C1 RID: 17857 RVA: 0x00177198 File Offset: 0x00175398
		public unsafe int _numResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__numResources);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__numResources)) = value;
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x060045C2 RID: 17858 RVA: 0x001771BC File Offset: 0x001753BC
		// (set) Token: 0x060045C3 RID: 17859 RVA: 0x001771F0 File Offset: 0x001753F0
		public unsafe UnmanagedMemoryStream _ums
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__ums);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnmanagedMemoryStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__ums), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x00177218 File Offset: 0x00175418
		// (set) Token: 0x060045C5 RID: 17861 RVA: 0x00177240 File Offset: 0x00175440
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x040039C1 RID: 14785
		private static readonly IntPtr NativeFieldInfoPtr__store;

		// Token: 0x040039C2 RID: 14786
		private static readonly IntPtr NativeFieldInfoPtr__resCache;

		// Token: 0x040039C3 RID: 14787
		private static readonly IntPtr NativeFieldInfoPtr__nameSectionOffset;

		// Token: 0x040039C4 RID: 14788
		private static readonly IntPtr NativeFieldInfoPtr__dataSectionOffset;

		// Token: 0x040039C5 RID: 14789
		private static readonly IntPtr NativeFieldInfoPtr__nameHashes;

		// Token: 0x040039C6 RID: 14790
		private static readonly IntPtr NativeFieldInfoPtr__nameHashesPtr;

		// Token: 0x040039C7 RID: 14791
		private static readonly IntPtr NativeFieldInfoPtr__namePositions;

		// Token: 0x040039C8 RID: 14792
		private static readonly IntPtr NativeFieldInfoPtr__namePositionsPtr;

		// Token: 0x040039C9 RID: 14793
		private static readonly IntPtr NativeFieldInfoPtr__typeTable;

		// Token: 0x040039CA RID: 14794
		private static readonly IntPtr NativeFieldInfoPtr__typeNamePositions;

		// Token: 0x040039CB RID: 14795
		private static readonly IntPtr NativeFieldInfoPtr__objFormatter;

		// Token: 0x040039CC RID: 14796
		private static readonly IntPtr NativeFieldInfoPtr__numResources;

		// Token: 0x040039CD RID: 14797
		private static readonly IntPtr NativeFieldInfoPtr__ums;

		// Token: 0x040039CE RID: 14798
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x040039CF RID: 14799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_Dictionary_2_String_ResourceLocator_0;

		// Token: 0x040039D0 RID: 14800
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Final_New_Void_0;

		// Token: 0x040039D1 RID: 14801
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040039D2 RID: 14802
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x040039D3 RID: 14803
		private static readonly IntPtr NativeMethodInfoPtr_ReadUnalignedI4_Internal_Static_Int32_ptr_Int32_0;

		// Token: 0x040039D4 RID: 14804
		private static readonly IntPtr NativeMethodInfoPtr_SkipString_Private_Void_0;

		// Token: 0x040039D5 RID: 14805
		private static readonly IntPtr NativeMethodInfoPtr_GetNameHash_Private_Int32_Int32_0;

		// Token: 0x040039D6 RID: 14806
		private static readonly IntPtr NativeMethodInfoPtr_GetNamePosition_Private_Int32_Int32_0;

		// Token: 0x040039D7 RID: 14807
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040039D8 RID: 14808
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IDictionaryEnumerator_0;

		// Token: 0x040039D9 RID: 14809
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumeratorInternal_Internal_ResourceEnumerator_0;

		// Token: 0x040039DA RID: 14810
		private static readonly IntPtr NativeMethodInfoPtr_FindPosForResource_Internal_Int32_String_0;

		// Token: 0x040039DB RID: 14811
		private static readonly IntPtr NativeMethodInfoPtr_CompareStringEqualsName_Private_Boolean_String_0;

		// Token: 0x040039DC RID: 14812
		private static readonly IntPtr NativeMethodInfoPtr_AllocateStringForNameIndex_Private_String_Int32_byref_Int32_0;

		// Token: 0x040039DD RID: 14813
		private static readonly IntPtr NativeMethodInfoPtr_GetValueForNameIndex_Private_Object_Int32_0;

		// Token: 0x040039DE RID: 14814
		private static readonly IntPtr NativeMethodInfoPtr_LoadString_Internal_String_Int32_0;

		// Token: 0x040039DF RID: 14815
		private static readonly IntPtr NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_0;

		// Token: 0x040039E0 RID: 14816
		private static readonly IntPtr NativeMethodInfoPtr_LoadObject_Internal_Object_Int32_byref_ResourceTypeCode_0;

		// Token: 0x040039E1 RID: 14817
		private static readonly IntPtr NativeMethodInfoPtr_LoadObjectV1_Internal_Object_Int32_0;

		// Token: 0x040039E2 RID: 14818
		private static readonly IntPtr NativeMethodInfoPtr__LoadObjectV1_Private_Object_Int32_0;

		// Token: 0x040039E3 RID: 14819
		private static readonly IntPtr NativeMethodInfoPtr_LoadObjectV2_Internal_Object_Int32_byref_ResourceTypeCode_0;

		// Token: 0x040039E4 RID: 14820
		private static readonly IntPtr NativeMethodInfoPtr__LoadObjectV2_Private_Object_Int32_byref_ResourceTypeCode_0;

		// Token: 0x040039E5 RID: 14821
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Private_Object_Int32_0;

		// Token: 0x040039E6 RID: 14822
		private static readonly IntPtr NativeMethodInfoPtr_ReadResources_Private_Void_0;

		// Token: 0x040039E7 RID: 14823
		private static readonly IntPtr NativeMethodInfoPtr__ReadResources_Private_Void_0;

		// Token: 0x040039E8 RID: 14824
		private static readonly IntPtr NativeMethodInfoPtr_FindType_Private_RuntimeType_Int32_0;

		// Token: 0x020005D5 RID: 1493
		public sealed class ResourceEnumerator : Object
		{
			// Token: 0x060045C6 RID: 17862 RVA: 0x00177264 File Offset: 0x00175464
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339396, XrefRangeEnd = 1339398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceEnumerator(ResourceReader reader)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_ResourceReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060045C7 RID: 17863 RVA: 0x001772C8 File Offset: 0x001754C8
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001083 RID: 4227
			// (get) Token: 0x060045C8 RID: 17864 RVA: 0x00177318 File Offset: 0x00175518
			public unsafe Object Key
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339398, XrefRangeEnd = 1339424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17001084 RID: 4228
			// (get) Token: 0x060045C9 RID: 17865 RVA: 0x00177370 File Offset: 0x00175570
			public unsafe Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339424, XrefRangeEnd = 1339428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x17001085 RID: 4229
			// (get) Token: 0x060045CA RID: 17866 RVA: 0x001773C8 File Offset: 0x001755C8
			public unsafe int DataPosition
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17001086 RID: 4230
			// (get) Token: 0x060045CB RID: 17867 RVA: 0x00177418 File Offset: 0x00175618
			public unsafe DictionaryEntry Entry
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1339447, RefRangeEnd = 1339448, XrefRangeStart = 1339428, XrefRangeEnd = 1339447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new DictionaryEntry(intPtr);
				}
			}

			// Token: 0x17001087 RID: 4231
			// (get) Token: 0x060045CC RID: 17868 RVA: 0x00177464 File Offset: 0x00175664
			public unsafe Object Value
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339448, XrefRangeEnd = 1339474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060045CD RID: 17869 RVA: 0x001774BC File Offset: 0x001756BC
			[CallerCount(0)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060045CE RID: 17870 RVA: 0x00177500 File Offset: 0x00175700
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceEnumerator()
			{
				Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceReader>.NativeClassPtr, "ResourceEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr);
				ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, "_reader");
				ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentIsValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, "_currentIsValid");
				ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, "_currentName");
				ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__dataPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, "_dataPosition");
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_ResourceReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672488);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672489);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672490);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672491);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672492);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672493);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672494);
				ResourceReader.ResourceEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceReader.ResourceEnumerator>.NativeClassPtr, 100672495);
			}

			// Token: 0x060045CF RID: 17871 RVA: 0x0000215C File Offset: 0x0000035C
			public ResourceEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700107F RID: 4223
			// (get) Token: 0x060045D0 RID: 17872 RVA: 0x0017761C File Offset: 0x0017581C
			// (set) Token: 0x060045D1 RID: 17873 RVA: 0x00177650 File Offset: 0x00175850
			public unsafe ResourceReader _reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001080 RID: 4224
			// (get) Token: 0x060045D2 RID: 17874 RVA: 0x00177678 File Offset: 0x00175878
			// (set) Token: 0x060045D3 RID: 17875 RVA: 0x001776A0 File Offset: 0x001758A0
			public unsafe bool _currentIsValid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentIsValid);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentIsValid)) = value;
				}
			}

			// Token: 0x17001081 RID: 4225
			// (get) Token: 0x060045D4 RID: 17876 RVA: 0x001776C4 File Offset: 0x001758C4
			// (set) Token: 0x060045D5 RID: 17877 RVA: 0x001776EC File Offset: 0x001758EC
			public unsafe int _currentName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentName);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__currentName)) = value;
				}
			}

			// Token: 0x17001082 RID: 4226
			// (get) Token: 0x060045D6 RID: 17878 RVA: 0x00177710 File Offset: 0x00175910
			// (set) Token: 0x060045D7 RID: 17879 RVA: 0x00177738 File Offset: 0x00175938
			public unsafe int _dataPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__dataPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceReader.ResourceEnumerator.NativeFieldInfoPtr__dataPosition)) = value;
				}
			}

			// Token: 0x040039E9 RID: 14825
			private static readonly IntPtr NativeFieldInfoPtr__reader;

			// Token: 0x040039EA RID: 14826
			private static readonly IntPtr NativeFieldInfoPtr__currentIsValid;

			// Token: 0x040039EB RID: 14827
			private static readonly IntPtr NativeFieldInfoPtr__currentName;

			// Token: 0x040039EC RID: 14828
			private static readonly IntPtr NativeFieldInfoPtr__dataPosition;

			// Token: 0x040039ED RID: 14829
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ResourceReader_0;

			// Token: 0x040039EE RID: 14830
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x040039EF RID: 14831
			private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040039F0 RID: 14832
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040039F1 RID: 14833
			private static readonly IntPtr NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0;

			// Token: 0x040039F2 RID: 14834
			private static readonly IntPtr NativeMethodInfoPtr_get_Entry_Public_Virtual_Final_New_get_DictionaryEntry_0;

			// Token: 0x040039F3 RID: 14835
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_Object_0;

			// Token: 0x040039F4 RID: 14836
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
		}
	}
}
