using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Events;

namespace UnityEngine.Rendering
{
	// Token: 0x02000129 RID: 297
	public class AtlasAllocator : Object
	{
		// Token: 0x06000DFB RID: 3579 RVA: 0x00043530 File Offset: 0x00041730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933317, RefRangeEnd = 933318, XrefRangeStart = 933275, XrefRangeEnd = 933317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AtlasAllocator(int width, int height, bool potPadding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref potPadding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x000435B4 File Offset: 0x000417B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 933321, RefRangeEnd = 933323, XrefRangeStart = 933318, XrefRangeEnd = 933321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Allocate(ref Vector4 result, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00043640 File Offset: 0x00041840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933323, XrefRangeEnd = 933324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x00043684 File Offset: 0x00041884
		// Note: this type is marked as 'beforefieldinit'.
		static AtlasAllocator()
		{
			Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "AtlasAllocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr);
			AtlasAllocator.NativeFieldInfoPtr_m_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "m_Root");
			AtlasAllocator.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "m_Width");
			AtlasAllocator.NativeFieldInfoPtr_m_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "m_Height");
			AtlasAllocator.NativeFieldInfoPtr_powerOfTwoPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "powerOfTwoPadding");
			AtlasAllocator.NativeFieldInfoPtr_m_NodePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "m_NodePool");
			AtlasAllocator.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, 100664722);
			AtlasAllocator.NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, 100664723);
			AtlasAllocator.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, 100664724);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public AtlasAllocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00043754 File Offset: 0x00041954
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00043788 File Offset: 0x00041988
		public unsafe AtlasAllocator.AtlasNode m_Root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocator.AtlasNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x000437B0 File Offset: 0x000419B0
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x000437D8 File Offset: 0x000419D8
		public unsafe int m_Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Width)) = value;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x000437FC File Offset: 0x000419FC
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x00043824 File Offset: 0x00041A24
		public unsafe int m_Height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_Height)) = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00043848 File Offset: 0x00041A48
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00043870 File Offset: 0x00041A70
		public unsafe bool powerOfTwoPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_powerOfTwoPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_powerOfTwoPadding)) = value;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00043894 File Offset: 0x00041A94
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x000438C8 File Offset: 0x00041AC8
		public unsafe ObjectPool<AtlasAllocator.AtlasNode> m_NodePool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_NodePool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<AtlasAllocator.AtlasNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.NativeFieldInfoPtr_m_NodePool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeFieldInfoPtr_m_Root;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeFieldInfoPtr_m_Height;

		// Token: 0x04000A41 RID: 2625
		private static readonly IntPtr NativeFieldInfoPtr_powerOfTwoPadding;

		// Token: 0x04000A42 RID: 2626
		private static readonly IntPtr NativeFieldInfoPtr_m_NodePool;

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Boolean_byref_Vector4_Int32_Int32_0;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x0200012A RID: 298
		public class AtlasNode : Object
		{
			// Token: 0x06000E0A RID: 3594 RVA: 0x000438F0 File Offset: 0x00041AF0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 933258, RefRangeEnd = 933259, XrefRangeStart = 933250, XrefRangeEnd = 933258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AtlasAllocator.AtlasNode Allocate(ref ObjectPool<AtlasAllocator.AtlasNode> pool, int width, int height, bool powerOfTwoPadding)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(pool);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref powerOfTwoPadding;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.AtlasNode.NativeMethodInfoPtr_Allocate_Public_AtlasNode_byref_ObjectPool_1_AtlasNode_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				pool = ((intPtr4 == 0) ? null : new ObjectPool(intPtr4));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<AtlasAllocator.AtlasNode>(intPtr5) : null;
			}

			// Token: 0x06000E0B RID: 3595 RVA: 0x000439B8 File Offset: 0x00041BB8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 933270, RefRangeEnd = 933274, XrefRangeStart = 933259, XrefRangeEnd = 933270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Release(ref ObjectPool<AtlasAllocator.AtlasNode> pool)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(pool);
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.AtlasNode.NativeMethodInfoPtr_Release_Public_Void_byref_ObjectPool_1_AtlasNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					pool = ((intPtr4 == 0) ? null : new ObjectPool(intPtr4));
				}
			}

			// Token: 0x06000E0C RID: 3596 RVA: 0x00043A34 File Offset: 0x00041C34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933274, XrefRangeEnd = 933275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AtlasNode()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.AtlasNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E0D RID: 3597 RVA: 0x00043A80 File Offset: 0x00041C80
			// Note: this type is marked as 'beforefieldinit'.
			static AtlasNode()
			{
				Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "AtlasNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr);
				AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_RightChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, "m_RightChild");
				AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_BottomChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, "m_BottomChild");
				AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_Rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, "m_Rect");
				AtlasAllocator.AtlasNode.NativeMethodInfoPtr_Allocate_Public_AtlasNode_byref_ObjectPool_1_AtlasNode_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, 100664725);
				AtlasAllocator.AtlasNode.NativeMethodInfoPtr_Release_Public_Void_byref_ObjectPool_1_AtlasNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, 100664726);
				AtlasAllocator.AtlasNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.AtlasNode>.NativeClassPtr, 100664727);
			}

			// Token: 0x06000E0E RID: 3598 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public AtlasNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00043B24 File Offset: 0x00041D24
			// (set) Token: 0x06000E10 RID: 3600 RVA: 0x00043B58 File Offset: 0x00041D58
			public unsafe AtlasAllocator.AtlasNode m_RightChild
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_RightChild);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocator.AtlasNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_RightChild), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000403 RID: 1027
			// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00043B80 File Offset: 0x00041D80
			// (set) Token: 0x06000E12 RID: 3602 RVA: 0x00043BB4 File Offset: 0x00041DB4
			public unsafe AtlasAllocator.AtlasNode m_BottomChild
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_BottomChild);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocator.AtlasNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_BottomChild), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00043BDC File Offset: 0x00041DDC
			// (set) Token: 0x06000E14 RID: 3604 RVA: 0x00043C04 File Offset: 0x00041E04
			public unsafe Vector4 m_Rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_Rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AtlasAllocator.AtlasNode.NativeFieldInfoPtr_m_Rect)) = value;
				}
			}

			// Token: 0x04000A46 RID: 2630
			private static readonly IntPtr NativeFieldInfoPtr_m_RightChild;

			// Token: 0x04000A47 RID: 2631
			private static readonly IntPtr NativeFieldInfoPtr_m_BottomChild;

			// Token: 0x04000A48 RID: 2632
			private static readonly IntPtr NativeFieldInfoPtr_m_Rect;

			// Token: 0x04000A49 RID: 2633
			private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_AtlasNode_byref_ObjectPool_1_AtlasNode_Int32_Int32_Boolean_0;

			// Token: 0x04000A4A RID: 2634
			private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_byref_ObjectPool_1_AtlasNode_0;

			// Token: 0x04000A4B RID: 2635
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200012B RID: 299
		[ObfuscatedName("UnityEngine.Rendering.AtlasAllocator/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique : Object
		{
			// Token: 0x06000E15 RID: 3605 RVA: 0x00043C28 File Offset: 0x00041E28
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E16 RID: 3606 RVA: 0x00043C74 File Offset: 0x00041E74
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__6_0(AtlasAllocator.AtlasNode _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr___ctor_b__6_0_Internal_Void_AtlasNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E17 RID: 3607 RVA: 0x00043CD0 File Offset: 0x00041ED0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__6_1(AtlasAllocator.AtlasNode _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr___ctor_b__6_1_Internal_Void_AtlasNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000E18 RID: 3608 RVA: 0x00043D2C File Offset: 0x00041F2C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique()
			{
				Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AtlasAllocator>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr);
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, "<>9");
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, "<>9__6_0");
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, "<>9__6_1");
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, 100664729);
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr___ctor_b__6_0_Internal_Void_AtlasNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, 100664730);
				AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeMethodInfoPtr___ctor_b__6_1_Internal_Void_AtlasNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>.NativeClassPtr, 100664731);
			}

			// Token: 0x06000E19 RID: 3609 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06000E1A RID: 3610 RVA: 0x00043DD0 File Offset: 0x00041FD0
			// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00043DFB File Offset: 0x00041FFB
			public unsafe static AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06000E1C RID: 3612 RVA: 0x00043E10 File Offset: 0x00042010
			// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00043E3B File Offset: 0x0004203B
			public unsafe static UnityAction<AtlasAllocator.AtlasNode> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<AtlasAllocator.AtlasNode>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00043E50 File Offset: 0x00042050
			// (set) Token: 0x06000E1F RID: 3615 RVA: 0x00043E7B File Offset: 0x0004207B
			public unsafe static UnityAction<AtlasAllocator.AtlasNode> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<AtlasAllocator.AtlasNode>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AtlasAllocator.ObjectCompilerGeneratedNPrivateSealedObUn1AtUn1AtUnique.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A4C RID: 2636
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000A4D RID: 2637
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04000A4E RID: 2638
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x04000A4F RID: 2639
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000A50 RID: 2640
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__6_0_Internal_Void_AtlasNode_0;

			// Token: 0x04000A51 RID: 2641
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__6_1_Internal_Void_AtlasNode_0;
		}
	}
}
