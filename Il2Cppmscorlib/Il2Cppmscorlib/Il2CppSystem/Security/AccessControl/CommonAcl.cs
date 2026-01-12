using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000400 RID: 1024
	public class CommonAcl : GenericAcl
	{
		// Token: 0x060031E5 RID: 12773 RVA: 0x00118110 File Offset: 0x00116310
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1317323, RefRangeEnd = 1317327, XrefRangeStart = 1317297, XrefRangeEnd = 1317323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonAcl(bool isContainer, bool isDS, RawAcl rawAcl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawAcl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x00118198 File Offset: 0x00116398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317327, XrefRangeEnd = 1317338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonAcl(bool isContainer, bool isDS, byte revision, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref revision;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x00118230 File Offset: 0x00116430
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1317356, RefRangeEnd = 1317364, XrefRangeStart = 1317338, XrefRangeEnd = 1317356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonAcl(bool isContainer, bool isDS, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x001182B4 File Offset: 0x001164B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317364, XrefRangeEnd = 1317366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(bool isContainer, bool isDS, RawAcl rawAcl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawAcl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x00118334 File Offset: 0x00116534
		public unsafe override int BinaryLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_Final_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x00118384 File Offset: 0x00116584
		public unsafe override int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317366, XrefRangeEnd = 1317367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x001183D4 File Offset: 0x001165D4
		public unsafe bool IsCanonical
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_IsCanonical_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x00118424 File Offset: 0x00116624
		public unsafe bool IsContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x00118474 File Offset: 0x00116674
		public unsafe bool IsDS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x001184C4 File Offset: 0x001166C4
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x00118514 File Offset: 0x00116714
		public unsafe bool IsAefa
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_IsAefa_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_set_IsAefa_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x00118568 File Offset: 0x00116768
		public unsafe override byte Revision
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317367, XrefRangeEnd = 1317368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_Revision_Public_Virtual_Final_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AC7 RID: 2759
		public unsafe override GenericAce this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317368, XrefRangeEnd = 1317373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_get_GenericAce_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317373, XrefRangeEnd = 1317379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_set_Void_Int32_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x0011868C File Offset: 0x0011688C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317379, XrefRangeEnd = 1317380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Final_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x001186F8 File Offset: 0x001168F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317380, XrefRangeEnd = 1317402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Purge(SecurityIdentifier sid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_Purge_Public_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x00118754 File Offset: 0x00116954
		[CallerCount(0)]
		public unsafe void RequireCanonicity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_RequireCanonicity_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x00118798 File Offset: 0x00116998
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1317415, RefRangeEnd = 1317428, XrefRangeStart = 1317402, XrefRangeEnd = 1317415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CanonicalizeAndClearAefa()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_CanonicalizeAndClearAefa_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x001187DC File Offset: 0x001169DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1317434, RefRangeEnd = 1317436, XrefRangeStart = 1317428, XrefRangeEnd = 1317434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsAceMeaningless(GenericAce ace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommonAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_New_Boolean_GenericAce_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x00118850 File Offset: 0x00116A50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317439, RefRangeEnd = 1317440, XrefRangeStart = 1317436, XrefRangeEnd = 1317439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TestCanonicity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_TestCanonicity_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031F9 RID: 12793 RVA: 0x001188A0 File Offset: 0x00116AA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1317446, RefRangeEnd = 1317447, XrefRangeStart = 1317440, XrefRangeEnd = 1317446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCanonicalExplicitDenyAceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_GetCanonicalExplicitDenyAceCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x001188F0 File Offset: 0x00116AF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1317447, RefRangeEnd = 1317451, XrefRangeStart = 1317447, XrefRangeEnd = 1317447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCanonicalExplicitAceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_GetCanonicalExplicitAceCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x00118940 File Offset: 0x00116B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317451, XrefRangeEnd = 1317456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MergeExplicitAces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_MergeExplicitAces_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x00118984 File Offset: 0x00116B84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1317504, RefRangeEnd = 1317506, XrefRangeStart = 1317456, XrefRangeEnd = 1317504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericAce MergeExplicitAcePair(GenericAce ace1, GenericAce ace2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ace2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_MergeExplicitAcePair_Private_GenericAce_GenericAce_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x00118A0C File Offset: 0x00116C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317506, XrefRangeEnd = 1317509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetObjectAceTypeGuids(ObjectAce ace, out Guid type, out Guid inheritedType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inheritedType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_GetObjectAceTypeGuids_Private_Static_Void_ObjectAce_byref_Guid_byref_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00118A80 File Offset: 0x00116C80
		[CallerCount(0)]
		public unsafe virtual void ApplyCanonicalSortToExplicitAces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommonAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x00118AD0 File Offset: 0x00116CD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1317513, RefRangeEnd = 1317516, XrefRangeStart = 1317509, XrefRangeEnd = 1317513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyCanonicalSortToExplicitAces(int start, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x00118B38 File Offset: 0x00116D38
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1317524, RefRangeEnd = 1317535, XrefRangeStart = 1317516, XrefRangeEnd = 1317524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAces<T>(CommonAcl.RemoveAcesCallback<T> callback) where T : GenericAce
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.MethodInfoStoreGeneric_RemoveAces_Internal_Void_RemoveAcesCallback_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x00118B94 File Offset: 0x00116D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317535, XrefRangeEnd = 1317537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAce(AceQualifier aceQualifier, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref auditFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_AddAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x00118C4C File Offset: 0x00116E4C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1317546, RefRangeEnd = 1317556, XrefRangeStart = 1317537, XrefRangeEnd = 1317546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QualifiedAce AddAceGetQualifiedAce(AceQualifier aceQualifier, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref auditFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_AddAceGetQualifiedAce_Private_QualifiedAce_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<QualifiedAce>(intPtr3) : null;
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x00118D18 File Offset: 0x00116F18
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1317581, RefRangeEnd = 1317592, XrefRangeStart = 1317556, XrefRangeEnd = 1317581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAce(QualifiedAce newAce)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newAce);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_AddAce_Private_Void_QualifiedAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x00118D74 File Offset: 0x00116F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317592, XrefRangeEnd = 1317597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GenericAce CopyAce(GenericAce ace)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_CopyAce_Private_Static_GenericAce_GenericAce_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
			}
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x00118DD4 File Offset: 0x00116FD4
		[CallerCount(0)]
		public unsafe virtual int GetAceInsertPosition(AceQualifier aceQualifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommonAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Abstract_Virtual_New_Int32_AceQualifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x00118E44 File Offset: 0x00117044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317597, XrefRangeEnd = 1317598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AceFlags GetAceFlags(InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inheritanceFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref auditFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_GetAceFlags_Private_AceFlags_InheritanceFlags_PropagationFlags_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x00118ECC File Offset: 0x001170CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317598, XrefRangeEnd = 1317621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAceSpecific(AceQualifier aceQualifier, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref auditFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_RemoveAceSpecific_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x00118F84 File Offset: 0x00117184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317621, XrefRangeEnd = 1317646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAce(AceQualifier aceQualifier, SecurityIdentifier sid, int accessMask, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceQualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceFlags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationFlags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref auditFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_SetAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x0011903C File Offset: 0x0011723C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317646, XrefRangeEnd = 1317670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAce(QualifiedAce newAce)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newAce);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.NativeMethodInfoPtr_SetAce_Private_Void_QualifiedAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x00119098 File Offset: 0x00117298
		// Note: this type is marked as 'beforefieldinit'.
		static CommonAcl()
		{
			Il2CppClassPointerStore<CommonAcl>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "CommonAcl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr);
			CommonAcl.NativeFieldInfoPtr_is_aefa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "is_aefa");
			CommonAcl.NativeFieldInfoPtr_is_canonical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "is_canonical");
			CommonAcl.NativeFieldInfoPtr_is_container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "is_container");
			CommonAcl.NativeFieldInfoPtr_is_ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "is_ds");
			CommonAcl.NativeFieldInfoPtr_raw_acl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "raw_acl");
			CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670315);
			CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670316);
			CommonAcl.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670317);
			CommonAcl.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670318);
			CommonAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_Final_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670319);
			CommonAcl.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670320);
			CommonAcl.NativeMethodInfoPtr_get_IsCanonical_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670321);
			CommonAcl.NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670322);
			CommonAcl.NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670323);
			CommonAcl.NativeMethodInfoPtr_get_IsAefa_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670324);
			CommonAcl.NativeMethodInfoPtr_set_IsAefa_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670325);
			CommonAcl.NativeMethodInfoPtr_get_Revision_Public_Virtual_Final_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670326);
			CommonAcl.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_get_GenericAce_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670327);
			CommonAcl.NativeMethodInfoPtr_set_Item_Public_Virtual_Final_set_Void_Int32_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670328);
			CommonAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Final_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670329);
			CommonAcl.NativeMethodInfoPtr_Purge_Public_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670330);
			CommonAcl.NativeMethodInfoPtr_RequireCanonicity_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670331);
			CommonAcl.NativeMethodInfoPtr_CanonicalizeAndClearAefa_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670332);
			CommonAcl.NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_New_Boolean_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670333);
			CommonAcl.NativeMethodInfoPtr_TestCanonicity_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670334);
			CommonAcl.NativeMethodInfoPtr_GetCanonicalExplicitDenyAceCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670335);
			CommonAcl.NativeMethodInfoPtr_GetCanonicalExplicitAceCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670336);
			CommonAcl.NativeMethodInfoPtr_MergeExplicitAces_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670337);
			CommonAcl.NativeMethodInfoPtr_MergeExplicitAcePair_Private_GenericAce_GenericAce_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670338);
			CommonAcl.NativeMethodInfoPtr_GetObjectAceTypeGuids_Private_Static_Void_ObjectAce_byref_Guid_byref_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670339);
			CommonAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670340);
			CommonAcl.NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670341);
			CommonAcl.NativeMethodInfoPtr_RemoveAces_Internal_Void_RemoveAcesCallback_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670342);
			CommonAcl.NativeMethodInfoPtr_AddAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670343);
			CommonAcl.NativeMethodInfoPtr_AddAceGetQualifiedAce_Private_QualifiedAce_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670344);
			CommonAcl.NativeMethodInfoPtr_AddAce_Private_Void_QualifiedAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670345);
			CommonAcl.NativeMethodInfoPtr_CopyAce_Private_Static_GenericAce_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670346);
			CommonAcl.NativeMethodInfoPtr_GetAceInsertPosition_Internal_Abstract_Virtual_New_Int32_AceQualifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670347);
			CommonAcl.NativeMethodInfoPtr_GetAceFlags_Private_AceFlags_InheritanceFlags_PropagationFlags_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670348);
			CommonAcl.NativeMethodInfoPtr_RemoveAceSpecific_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670349);
			CommonAcl.NativeMethodInfoPtr_SetAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670350);
			CommonAcl.NativeMethodInfoPtr_SetAce_Private_Void_QualifiedAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, 100670351);
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x00119410 File Offset: 0x00117610
		public CommonAcl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x0011941C File Offset: 0x0011761C
		// (set) Token: 0x0600320D RID: 12813 RVA: 0x00119444 File Offset: 0x00117644
		public unsafe bool is_aefa
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_aefa);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_aefa)) = value;
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x00119468 File Offset: 0x00117668
		// (set) Token: 0x0600320F RID: 12815 RVA: 0x00119490 File Offset: 0x00117690
		public unsafe bool is_canonical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_canonical);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_canonical)) = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x001194B4 File Offset: 0x001176B4
		// (set) Token: 0x06003211 RID: 12817 RVA: 0x001194DC File Offset: 0x001176DC
		public unsafe bool is_container
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_container);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_container)) = value;
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06003212 RID: 12818 RVA: 0x00119500 File Offset: 0x00117700
		// (set) Token: 0x06003213 RID: 12819 RVA: 0x00119528 File Offset: 0x00117728
		public unsafe bool is_ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_ds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_is_ds)) = value;
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x0011954C File Offset: 0x0011774C
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x00119580 File Offset: 0x00117780
		public unsafe RawAcl raw_acl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_raw_acl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RawAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.NativeFieldInfoPtr_raw_acl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002BDB RID: 11227
		private static readonly IntPtr NativeFieldInfoPtr_is_aefa;

		// Token: 0x04002BDC RID: 11228
		private static readonly IntPtr NativeFieldInfoPtr_is_canonical;

		// Token: 0x04002BDD RID: 11229
		private static readonly IntPtr NativeFieldInfoPtr_is_container;

		// Token: 0x04002BDE RID: 11230
		private static readonly IntPtr NativeFieldInfoPtr_is_ds;

		// Token: 0x04002BDF RID: 11231
		private static readonly IntPtr NativeFieldInfoPtr_raw_acl;

		// Token: 0x04002BE0 RID: 11232
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_RawAcl_0;

		// Token: 0x04002BE1 RID: 11233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Byte_Int32_0;

		// Token: 0x04002BE2 RID: 11234
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Int32_0;

		// Token: 0x04002BE3 RID: 11235
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawAcl_0;

		// Token: 0x04002BE4 RID: 11236
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_Final_get_Int32_0;

		// Token: 0x04002BE5 RID: 11237
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_get_Int32_0;

		// Token: 0x04002BE6 RID: 11238
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCanonical_Public_get_Boolean_0;

		// Token: 0x04002BE7 RID: 11239
		private static readonly IntPtr NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0;

		// Token: 0x04002BE8 RID: 11240
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0;

		// Token: 0x04002BE9 RID: 11241
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAefa_Internal_get_Boolean_0;

		// Token: 0x04002BEA RID: 11242
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAefa_Internal_set_Void_Boolean_0;

		// Token: 0x04002BEB RID: 11243
		private static readonly IntPtr NativeMethodInfoPtr_get_Revision_Public_Virtual_Final_get_Byte_0;

		// Token: 0x04002BEC RID: 11244
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_get_GenericAce_Int32_0;

		// Token: 0x04002BED RID: 11245
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_Final_set_Void_Int32_GenericAce_0;

		// Token: 0x04002BEE RID: 11246
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Final_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002BEF RID: 11247
		private static readonly IntPtr NativeMethodInfoPtr_Purge_Public_Void_SecurityIdentifier_0;

		// Token: 0x04002BF0 RID: 11248
		private static readonly IntPtr NativeMethodInfoPtr_RequireCanonicity_Internal_Void_0;

		// Token: 0x04002BF1 RID: 11249
		private static readonly IntPtr NativeMethodInfoPtr_CanonicalizeAndClearAefa_Internal_Void_0;

		// Token: 0x04002BF2 RID: 11250
		private static readonly IntPtr NativeMethodInfoPtr_IsAceMeaningless_Internal_Virtual_New_Boolean_GenericAce_0;

		// Token: 0x04002BF3 RID: 11251
		private static readonly IntPtr NativeMethodInfoPtr_TestCanonicity_Private_Boolean_0;

		// Token: 0x04002BF4 RID: 11252
		private static readonly IntPtr NativeMethodInfoPtr_GetCanonicalExplicitDenyAceCount_Internal_Int32_0;

		// Token: 0x04002BF5 RID: 11253
		private static readonly IntPtr NativeMethodInfoPtr_GetCanonicalExplicitAceCount_Internal_Int32_0;

		// Token: 0x04002BF6 RID: 11254
		private static readonly IntPtr NativeMethodInfoPtr_MergeExplicitAces_Private_Void_0;

		// Token: 0x04002BF7 RID: 11255
		private static readonly IntPtr NativeMethodInfoPtr_MergeExplicitAcePair_Private_GenericAce_GenericAce_GenericAce_0;

		// Token: 0x04002BF8 RID: 11256
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectAceTypeGuids_Private_Static_Void_ObjectAce_byref_Guid_byref_Guid_0;

		// Token: 0x04002BF9 RID: 11257
		private static readonly IntPtr NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x04002BFA RID: 11258
		private static readonly IntPtr NativeMethodInfoPtr_ApplyCanonicalSortToExplicitAces_Internal_Void_Int32_Int32_0;

		// Token: 0x04002BFB RID: 11259
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAces_Internal_Void_RemoveAcesCallback_1_T_0;

		// Token: 0x04002BFC RID: 11260
		private static readonly IntPtr NativeMethodInfoPtr_AddAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0;

		// Token: 0x04002BFD RID: 11261
		private static readonly IntPtr NativeMethodInfoPtr_AddAceGetQualifiedAce_Private_QualifiedAce_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0;

		// Token: 0x04002BFE RID: 11262
		private static readonly IntPtr NativeMethodInfoPtr_AddAce_Private_Void_QualifiedAce_0;

		// Token: 0x04002BFF RID: 11263
		private static readonly IntPtr NativeMethodInfoPtr_CopyAce_Private_Static_GenericAce_GenericAce_0;

		// Token: 0x04002C00 RID: 11264
		private static readonly IntPtr NativeMethodInfoPtr_GetAceInsertPosition_Internal_Abstract_Virtual_New_Int32_AceQualifier_0;

		// Token: 0x04002C01 RID: 11265
		private static readonly IntPtr NativeMethodInfoPtr_GetAceFlags_Private_AceFlags_InheritanceFlags_PropagationFlags_AuditFlags_0;

		// Token: 0x04002C02 RID: 11266
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAceSpecific_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0;

		// Token: 0x04002C03 RID: 11267
		private static readonly IntPtr NativeMethodInfoPtr_SetAce_Internal_Void_AceQualifier_SecurityIdentifier_Int32_InheritanceFlags_PropagationFlags_AuditFlags_0;

		// Token: 0x04002C04 RID: 11268
		private static readonly IntPtr NativeMethodInfoPtr_SetAce_Private_Void_QualifiedAce_0;

		// Token: 0x02000401 RID: 1025
		public sealed class RemoveAcesCallback<T> : MulticastDelegate
		{
			// Token: 0x06003216 RID: 12822 RVA: 0x001195A8 File Offset: 0x001177A8
			[CallerCount(62)]
			[CachedScanResults(RefRangeStart = 697459, RefRangeEnd = 697521, XrefRangeStart = 697459, XrefRangeEnd = 697521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RemoveAcesCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl.RemoveAcesCallback<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.RemoveAcesCallback<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003217 RID: 12823 RVA: 0x00119620 File Offset: 0x00117820
			[CallerCount(0)]
			public unsafe bool Invoke(T ace)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = ace;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref ace;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CommonAcl.RemoveAcesCallback<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06003218 RID: 12824 RVA: 0x001196C8 File Offset: 0x001178C8
			// Note: this type is marked as 'beforefieldinit'.
			static RemoveAcesCallback()
			{
				Il2CppClassPointerStore<CommonAcl.RemoveAcesCallback<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "RemoveAcesCallback`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				CommonAcl.RemoveAcesCallback<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.RemoveAcesCallback<T>>.NativeClassPtr, 100670352);
				CommonAcl.RemoveAcesCallback<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.RemoveAcesCallback<T>>.NativeClassPtr, 100670353);
			}

			// Token: 0x06003219 RID: 12825 RVA: 0x00005EF1 File Offset: 0x000040F1
			public RemoveAcesCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600321A RID: 12826 RVA: 0x0011974C File Offset: 0x0011794C
			public static implicit operator CommonAcl.RemoveAcesCallback<T>(Func<T, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<CommonAcl.RemoveAcesCallback<T>>(A_0);
			}

			// Token: 0x0600321B RID: 12827 RVA: 0x00119754 File Offset: 0x00117954
			public static CommonAcl.RemoveAcesCallback<T>operator +(CommonAcl.RemoveAcesCallback<T> A_0, CommonAcl.RemoveAcesCallback<T> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<CommonAcl.RemoveAcesCallback<T>>();
			}

			// Token: 0x0600321C RID: 12828 RVA: 0x00119762 File Offset: 0x00117962
			public static CommonAcl.RemoveAcesCallback<T>operator -(CommonAcl.RemoveAcesCallback<T> A_0, CommonAcl.RemoveAcesCallback<T> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<CommonAcl.RemoveAcesCallback<T>>();
				}
				return delegate2;
			}

			// Token: 0x04002C05 RID: 11269
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002C06 RID: 11270
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_T_0;
		}

		// Token: 0x02000402 RID: 1026
		[ObfuscatedName("System.Security.AccessControl.CommonAcl/<>c__DisplayClass30_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSesiUnique : Object
		{
			// Token: 0x0600321D RID: 12829 RVA: 0x00119774 File Offset: 0x00117974
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSesiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600321E RID: 12830 RVA: 0x001197C0 File Offset: 0x001179C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317284, XrefRangeEnd = 1317288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Purge_b__0(KnownAce ace)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeMethodInfoPtr__Purge_b__0_Internal_Boolean_KnownAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600321F RID: 12831 RVA: 0x00119828 File Offset: 0x00117A28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSesiUnique()
			{
				Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "<>c__DisplayClass30_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeFieldInfoPtr_sid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr, "sid");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr, 100670354);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeMethodInfoPtr__Purge_b__0_Internal_Boolean_KnownAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique>.NativeClassPtr, 100670355);
			}

			// Token: 0x06003220 RID: 12832 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedSesiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000AC8 RID: 2760
			// (get) Token: 0x06003221 RID: 12833 RVA: 0x00119890 File Offset: 0x00117A90
			// (set) Token: 0x06003222 RID: 12834 RVA: 0x001198C4 File Offset: 0x00117AC4
			public unsafe SecurityIdentifier sid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeFieldInfoPtr_sid);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedSesiUnique.NativeFieldInfoPtr_sid), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002C07 RID: 11271
			private static readonly IntPtr NativeFieldInfoPtr_sid;

			// Token: 0x04002C08 RID: 11272
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002C09 RID: 11273
			private static readonly IntPtr NativeMethodInfoPtr__Purge_b__0_Internal_Boolean_KnownAce_0;
		}

		// Token: 0x02000403 RID: 1027
		[ObfuscatedName("System.Security.AccessControl.CommonAcl/<>c__DisplayClass53_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique : Object
		{
			// Token: 0x06003223 RID: 12835 RVA: 0x001198EC File Offset: 0x00117AEC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003224 RID: 12836 RVA: 0x00119938 File Offset: 0x00117B38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317288, XrefRangeEnd = 1317294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RemoveAceSpecific_b__0(CommonAce ace)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ace);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeMethodInfoPtr__RemoveAceSpecific_b__0_Internal_Boolean_CommonAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003225 RID: 12837 RVA: 0x001199A0 File Offset: 0x00117BA0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique()
			{
				Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "<>c__DisplayClass53_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_accessMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "accessMask");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_aceQualifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "aceQualifier");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_sid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "sid");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_inheritanceFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "inheritanceFlags");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_propagationFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "propagationFlags");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_auditFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, "auditFlags");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, 100670356);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeMethodInfoPtr__RemoveAceSpecific_b__0_Internal_Boolean_CommonAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique>.NativeClassPtr, 100670357);
			}

			// Token: 0x06003226 RID: 12838 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000AC9 RID: 2761
			// (get) Token: 0x06003227 RID: 12839 RVA: 0x00119A6C File Offset: 0x00117C6C
			// (set) Token: 0x06003228 RID: 12840 RVA: 0x00119A94 File Offset: 0x00117C94
			public unsafe int accessMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_accessMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_accessMask)) = value;
				}
			}

			// Token: 0x17000ACA RID: 2762
			// (get) Token: 0x06003229 RID: 12841 RVA: 0x00119AB8 File Offset: 0x00117CB8
			// (set) Token: 0x0600322A RID: 12842 RVA: 0x00119AE0 File Offset: 0x00117CE0
			public unsafe AceQualifier aceQualifier
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_aceQualifier);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_aceQualifier)) = value;
				}
			}

			// Token: 0x17000ACB RID: 2763
			// (get) Token: 0x0600322B RID: 12843 RVA: 0x00119B04 File Offset: 0x00117D04
			// (set) Token: 0x0600322C RID: 12844 RVA: 0x00119B38 File Offset: 0x00117D38
			public unsafe SecurityIdentifier sid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_sid);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_sid), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000ACC RID: 2764
			// (get) Token: 0x0600322D RID: 12845 RVA: 0x00119B60 File Offset: 0x00117D60
			// (set) Token: 0x0600322E RID: 12846 RVA: 0x00119B88 File Offset: 0x00117D88
			public unsafe InheritanceFlags inheritanceFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_inheritanceFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_inheritanceFlags)) = value;
				}
			}

			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x0600322F RID: 12847 RVA: 0x00119BAC File Offset: 0x00117DAC
			// (set) Token: 0x06003230 RID: 12848 RVA: 0x00119BD4 File Offset: 0x00117DD4
			public unsafe PropagationFlags propagationFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_propagationFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_propagationFlags)) = value;
				}
			}

			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x06003231 RID: 12849 RVA: 0x00119BF8 File Offset: 0x00117DF8
			// (set) Token: 0x06003232 RID: 12850 RVA: 0x00119C20 File Offset: 0x00117E20
			public unsafe AuditFlags auditFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_auditFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedInacAcSeacsiinInPrprUnique.NativeFieldInfoPtr_auditFlags)) = value;
				}
			}

			// Token: 0x04002C0A RID: 11274
			private static readonly IntPtr NativeFieldInfoPtr_accessMask;

			// Token: 0x04002C0B RID: 11275
			private static readonly IntPtr NativeFieldInfoPtr_aceQualifier;

			// Token: 0x04002C0C RID: 11276
			private static readonly IntPtr NativeFieldInfoPtr_sid;

			// Token: 0x04002C0D RID: 11277
			private static readonly IntPtr NativeFieldInfoPtr_inheritanceFlags;

			// Token: 0x04002C0E RID: 11278
			private static readonly IntPtr NativeFieldInfoPtr_propagationFlags;

			// Token: 0x04002C0F RID: 11279
			private static readonly IntPtr NativeFieldInfoPtr_auditFlags;

			// Token: 0x04002C10 RID: 11280
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002C11 RID: 11281
			private static readonly IntPtr NativeMethodInfoPtr__RemoveAceSpecific_b__0_Internal_Boolean_CommonAce_0;
		}

		// Token: 0x02000404 RID: 1028
		[ObfuscatedName("System.Security.AccessControl.CommonAcl/<>c__DisplayClass57_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedQuneUnique : Object
		{
			// Token: 0x06003233 RID: 12851 RVA: 0x00119C44 File Offset: 0x00117E44
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedQuneUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003234 RID: 12852 RVA: 0x00119C90 File Offset: 0x00117E90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317294, XrefRangeEnd = 1317297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SetAce_b__0(QualifiedAce oldAce)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldAce);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeMethodInfoPtr__SetAce_b__0_Internal_Boolean_QualifiedAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003235 RID: 12853 RVA: 0x00119CF8 File Offset: 0x00117EF8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedQuneUnique()
			{
				Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommonAcl>.NativeClassPtr, "<>c__DisplayClass57_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeFieldInfoPtr_newAce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr, "newAce");
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr, 100670358);
				CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeMethodInfoPtr__SetAce_b__0_Internal_Boolean_QualifiedAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique>.NativeClassPtr, 100670359);
			}

			// Token: 0x06003236 RID: 12854 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedQuneUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x06003237 RID: 12855 RVA: 0x00119D60 File Offset: 0x00117F60
			// (set) Token: 0x06003238 RID: 12856 RVA: 0x00119D94 File Offset: 0x00117F94
			public unsafe QualifiedAce newAce
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeFieldInfoPtr_newAce);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QualifiedAce>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonAcl.ObjectCompilerGeneratedNPrivateSealedQuneUnique.NativeFieldInfoPtr_newAce), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002C12 RID: 11282
			private static readonly IntPtr NativeFieldInfoPtr_newAce;

			// Token: 0x04002C13 RID: 11283
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002C14 RID: 11284
			private static readonly IntPtr NativeMethodInfoPtr__SetAce_b__0_Internal_Boolean_QualifiedAce_0;
		}

		// Token: 0x02000405 RID: 1029
		private sealed class MethodInfoStoreGeneric_RemoveAces_Internal_Void_RemoveAcesCallback_1_T_0<T>
		{
			// Token: 0x04002C15 RID: 11285
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CommonAcl.NativeMethodInfoPtr_RemoveAces_Internal_Void_RemoveAcesCallback_1_T_0, Il2CppClassPointerStore<CommonAcl>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
