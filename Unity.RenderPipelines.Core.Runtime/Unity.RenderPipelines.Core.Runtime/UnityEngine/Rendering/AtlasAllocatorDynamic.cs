using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x0200012E RID: 302
	public class AtlasAllocatorDynamic : Object
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x000457AC File Offset: 0x000439AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933683, RefRangeEnd = 933685, XrefRangeStart = 933665, XrefRangeEnd = 933683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AtlasAllocatorDynamic(int width, int height, int capacityAllocations)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacityAllocations;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00045830 File Offset: 0x00043A30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933689, RefRangeEnd = 933691, XrefRangeStart = 933685, XrefRangeEnd = 933689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Allocate(out Vector4 result, int key, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x000458CC File Offset: 0x00043ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933691, XrefRangeEnd = 933698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(int key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr_Release_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00045920 File Offset: 0x00043B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933698, XrefRangeEnd = 933704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00045964 File Offset: 0x00043B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933704, XrefRangeEnd = 933707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string DebugStringFromRoot(int depthMax = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depthMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr_DebugStringFromRoot_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x000459C4 File Offset: 0x00043BC4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 933778, RefRangeEnd = 933781, XrefRangeStart = 933707, XrefRangeEnd = 933778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugStringFromNode(ref string res, short n, int depthCurrent = 0, int depthMax = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(res);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthCurrent;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthMax;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.NativeMethodInfoPtr_DebugStringFromNode_Private_Void_byref_String_Int16_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			res = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00045A70 File Offset: 0x00043C70
		// Note: this type is marked as 'beforefieldinit'.
		static AtlasAllocatorDynamic()
		{
			Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "AtlasAllocatorDynamic");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr);
			AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "m_Width");
			AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "m_Height");
			AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "m_Pool");
			AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "m_Root");
			AtlasAllocatorDynamic.NativeFieldInfoPtr_m_NodeFromID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "m_NodeFromID");
			AtlasAllocatorDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664764);
			AtlasAllocatorDynamic.NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664765);
			AtlasAllocatorDynamic.NativeMethodInfoPtr_Release_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664766);
			AtlasAllocatorDynamic.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664767);
			AtlasAllocatorDynamic.NativeMethodInfoPtr_DebugStringFromRoot_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664768);
			AtlasAllocatorDynamic.NativeMethodInfoPtr_DebugStringFromNode_Private_Void_byref_String_Int16_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, 100664769);
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public AtlasAllocatorDynamic(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00045B7C File Offset: 0x00043D7C
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00045BA4 File Offset: 0x00043DA4
		public unsafe int m_Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Width)) = value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00045BC8 File Offset: 0x00043DC8
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00045BF0 File Offset: 0x00043DF0
		public unsafe int m_Height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Height)) = value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00045C14 File Offset: 0x00043E14
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00045C48 File Offset: 0x00043E48
		public unsafe AtlasAllocatorDynamic.AtlasNodePool m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Pool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocatorDynamic.AtlasNodePool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00045C70 File Offset: 0x00043E70
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00045C98 File Offset: 0x00043E98
		public unsafe short m_Root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Root);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_Root)) = value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00045CBC File Offset: 0x00043EBC
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00045CF0 File Offset: 0x00043EF0
		public unsafe Dictionary<int, short> m_NodeFromID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_NodeFromID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, short>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.NativeFieldInfoPtr_m_NodeFromID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeFieldInfoPtr_m_Height;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeFieldInfoPtr_m_Root;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeFieldInfoPtr_m_NodeFromID;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_Int32_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_Int32_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_DebugStringFromRoot_Public_String_Int32_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_DebugStringFromNode_Private_Void_byref_String_Int16_Int32_Int32_0;

		// Token: 0x0200012F RID: 303
		public class AtlasNodePool : Object
		{
			// Token: 0x06000E71 RID: 3697 RVA: 0x00045D18 File Offset: 0x00043F18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933626, XrefRangeEnd = 933631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AtlasNodePool(short capacity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref capacity;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr__ctor_Public_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E72 RID: 3698 RVA: 0x00045D78 File Offset: 0x00043F78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933631, XrefRangeEnd = 933632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E73 RID: 3699 RVA: 0x00045DBC File Offset: 0x00043FBC
			[CallerCount(0)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E74 RID: 3700 RVA: 0x00045E00 File Offset: 0x00044000
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 933634, RefRangeEnd = 933640, XrefRangeStart = 933632, XrefRangeEnd = 933634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe short AtlasNodeCreate(short parent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref parent;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_AtlasNodeCreate_Public_Int16_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E75 RID: 3701 RVA: 0x00045E64 File Offset: 0x00044064
			[CallerCount(0)]
			public unsafe void AtlasNodeFree(short index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_AtlasNodeFree_Public_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E76 RID: 3702 RVA: 0x00045EB8 File Offset: 0x000440B8
			// Note: this type is marked as 'beforefieldinit'.
			static AtlasNodePool()
			{
				Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "AtlasNodePool");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr);
				AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, "m_Nodes");
				AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, "m_Next");
				AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_FreelistHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, "m_FreelistHead");
				AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr__ctor_Public_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, 100664770);
				AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, 100664771);
				AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, 100664772);
				AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_AtlasNodeCreate_Public_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, 100664773);
				AtlasAllocatorDynamic.AtlasNodePool.NativeMethodInfoPtr_AtlasNodeFree_Public_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNodePool>.NativeClassPtr, 100664774);
			}

			// Token: 0x06000E77 RID: 3703 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public AtlasNodePool(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00045F84 File Offset: 0x00044184
			// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00045FB8 File Offset: 0x000441B8
			public unsafe Il2CppStructArray<AtlasAllocatorDynamic.AtlasNode> m_Nodes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Nodes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<AtlasAllocatorDynamic.AtlasNode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00045FE0 File Offset: 0x000441E0
			// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00046008 File Offset: 0x00044208
			public unsafe short m_Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Next);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_Next)) = value;
				}
			}

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x06000E7C RID: 3708 RVA: 0x0004602C File Offset: 0x0004422C
			// (set) Token: 0x06000E7D RID: 3709 RVA: 0x00046054 File Offset: 0x00044254
			public unsafe short m_FreelistHead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_FreelistHead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocatorDynamic.AtlasNodePool.NativeFieldInfoPtr_m_FreelistHead)) = value;
				}
			}

			// Token: 0x04000A90 RID: 2704
			private static readonly IntPtr NativeFieldInfoPtr_m_Nodes;

			// Token: 0x04000A91 RID: 2705
			private static readonly IntPtr NativeFieldInfoPtr_m_Next;

			// Token: 0x04000A92 RID: 2706
			private static readonly IntPtr NativeFieldInfoPtr_m_FreelistHead;

			// Token: 0x04000A93 RID: 2707
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int16_0;

			// Token: 0x04000A94 RID: 2708
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

			// Token: 0x04000A95 RID: 2709
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

			// Token: 0x04000A96 RID: 2710
			private static readonly IntPtr NativeMethodInfoPtr_AtlasNodeCreate_Public_Int16_Int16_0;

			// Token: 0x04000A97 RID: 2711
			private static readonly IntPtr NativeMethodInfoPtr_AtlasNodeFree_Public_Void_Int16_0;
		}

		// Token: 0x02000130 RID: 304
		[StructLayout(2)]
		public struct AtlasNode
		{
			// Token: 0x06000E7E RID: 3710 RVA: 0x00046078 File Offset: 0x00044278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933640, XrefRangeEnd = 933642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AtlasNode(short self, short parent)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref self;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E7F RID: 3711 RVA: 0x000460D0 File Offset: 0x000442D0
			[CallerCount(0)]
			public unsafe bool IsOccupied()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsOccupied_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E80 RID: 3712 RVA: 0x00046114 File Offset: 0x00044314
			[CallerCount(0)]
			public unsafe void SetIsOccupied()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_SetIsOccupied_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E81 RID: 3713 RVA: 0x00046148 File Offset: 0x00044348
			[CallerCount(0)]
			public unsafe void ClearIsOccupied()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ClearIsOccupied_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E82 RID: 3714 RVA: 0x0004617C File Offset: 0x0004437C
			[CallerCount(0)]
			public unsafe bool IsLeafNode()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsLeafNode_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E83 RID: 3715 RVA: 0x000461C0 File Offset: 0x000443C0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 933652, RefRangeEnd = 933657, XrefRangeStart = 933642, XrefRangeEnd = 933652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe short Allocate(AtlasAllocatorDynamic.AtlasNodePool pool, int width, int height)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_Allocate_Public_Int16_AtlasNodePool_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E84 RID: 3716 RVA: 0x00046240 File Offset: 0x00044440
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 933659, RefRangeEnd = 933662, XrefRangeStart = 933657, XrefRangeEnd = 933659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReleaseChildren(AtlasAllocatorDynamic.AtlasNodePool pool)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ReleaseChildren_Public_Void_AtlasNodePool_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E85 RID: 3717 RVA: 0x0004628C File Offset: 0x0004448C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 933663, RefRangeEnd = 933665, XrefRangeStart = 933662, XrefRangeEnd = 933663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReleaseAndMerge(AtlasAllocatorDynamic.AtlasNodePool pool)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ReleaseAndMerge_Public_Void_AtlasNodePool_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E86 RID: 3718 RVA: 0x000462D8 File Offset: 0x000444D8
			[CallerCount(0)]
			public unsafe bool IsMergeNeeded(AtlasAllocatorDynamic.AtlasNodePool pool)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsMergeNeeded_Public_Boolean_AtlasNodePool_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E87 RID: 3719 RVA: 0x00046330 File Offset: 0x00044530
			// Note: this type is marked as 'beforefieldinit'.
			static AtlasNode()
			{
				Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AtlasAllocatorDynamic>.NativeClassPtr, "AtlasNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr);
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_Self = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_Self");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_Parent");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_LeftChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_LeftChild");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_RightChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_RightChild");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_FreelistNext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_FreelistNext");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_Flags");
				AtlasAllocatorDynamic.AtlasNode.NativeFieldInfoPtr_m_Rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, "m_Rect");
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664775);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsOccupied_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664776);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_SetIsOccupied_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664777);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ClearIsOccupied_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664778);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsLeafNode_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664779);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_Allocate_Public_Int16_AtlasNodePool_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664780);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ReleaseChildren_Public_Void_AtlasNodePool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664781);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_ReleaseAndMerge_Public_Void_AtlasNodePool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664782);
				AtlasAllocatorDynamic.AtlasNode.NativeMethodInfoPtr_IsMergeNeeded_Public_Boolean_AtlasNodePool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, 100664783);
			}

			// Token: 0x06000E88 RID: 3720 RVA: 0x0004649B File Offset: 0x0004469B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AtlasAllocatorDynamic.AtlasNode>.NativeClassPtr, ref this));
			}

			// Token: 0x04000A98 RID: 2712
			private static readonly IntPtr NativeFieldInfoPtr_m_Self;

			// Token: 0x04000A99 RID: 2713
			private static readonly IntPtr NativeFieldInfoPtr_m_Parent;

			// Token: 0x04000A9A RID: 2714
			private static readonly IntPtr NativeFieldInfoPtr_m_LeftChild;

			// Token: 0x04000A9B RID: 2715
			private static readonly IntPtr NativeFieldInfoPtr_m_RightChild;

			// Token: 0x04000A9C RID: 2716
			private static readonly IntPtr NativeFieldInfoPtr_m_FreelistNext;

			// Token: 0x04000A9D RID: 2717
			private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

			// Token: 0x04000A9E RID: 2718
			private static readonly IntPtr NativeFieldInfoPtr_m_Rect;

			// Token: 0x04000A9F RID: 2719
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int16_Int16_0;

			// Token: 0x04000AA0 RID: 2720
			private static readonly IntPtr NativeMethodInfoPtr_IsOccupied_Public_Boolean_0;

			// Token: 0x04000AA1 RID: 2721
			private static readonly IntPtr NativeMethodInfoPtr_SetIsOccupied_Public_Void_0;

			// Token: 0x04000AA2 RID: 2722
			private static readonly IntPtr NativeMethodInfoPtr_ClearIsOccupied_Public_Void_0;

			// Token: 0x04000AA3 RID: 2723
			private static readonly IntPtr NativeMethodInfoPtr_IsLeafNode_Public_Boolean_0;

			// Token: 0x04000AA4 RID: 2724
			private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Int16_AtlasNodePool_Int32_Int32_0;

			// Token: 0x04000AA5 RID: 2725
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseChildren_Public_Void_AtlasNodePool_0;

			// Token: 0x04000AA6 RID: 2726
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseAndMerge_Public_Void_AtlasNodePool_0;

			// Token: 0x04000AA7 RID: 2727
			private static readonly IntPtr NativeMethodInfoPtr_IsMergeNeeded_Public_Boolean_AtlasNodePool_0;

			// Token: 0x04000AA8 RID: 2728
			[FieldOffset(0)]
			public short m_Self;

			// Token: 0x04000AA9 RID: 2729
			[FieldOffset(2)]
			public short m_Parent;

			// Token: 0x04000AAA RID: 2730
			[FieldOffset(4)]
			public short m_LeftChild;

			// Token: 0x04000AAB RID: 2731
			[FieldOffset(6)]
			public short m_RightChild;

			// Token: 0x04000AAC RID: 2732
			[FieldOffset(8)]
			public short m_FreelistNext;

			// Token: 0x04000AAD RID: 2733
			[FieldOffset(10)]
			public ushort m_Flags;

			// Token: 0x04000AAE RID: 2734
			[FieldOffset(16)]
			public Vector4 m_Rect;

			// Token: 0x02000131 RID: 305
			public enum AtlasNodeFlags : uint
			{
				// Token: 0x04000AB0 RID: 2736
				IsOccupied = 1U
			}
		}
	}
}
