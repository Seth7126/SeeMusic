using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200000F RID: 15
	public class PolyTree : PolyNode
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00004B00 File Offset: 0x00002D00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 720315, RefRangeEnd = 720317, XrefRangeStart = 720307, XrefRangeEnd = 720315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyTree.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004B44 File Offset: 0x00002D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720317, XrefRangeEnd = 720319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PolyNode GetFirst()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyTree.NativeMethodInfoPtr_GetFirst_Public_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr3) : null;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004B9C File Offset: 0x00002D9C
		public unsafe int Total
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 720325, RefRangeEnd = 720327, XrefRangeStart = 720319, XrefRangeEnd = 720325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyTree.NativeMethodInfoPtr_get_Total_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004BEC File Offset: 0x00002DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720327, XrefRangeEnd = 720336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PolyTree()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PolyTree>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyTree.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004C38 File Offset: 0x00002E38
		// Note: this type is marked as 'beforefieldinit'.
		static PolyTree()
		{
			Il2CppClassPointerStore<PolyTree>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PolyTree");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PolyTree>.NativeClassPtr);
			PolyTree.NativeFieldInfoPtr_m_AllPolys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyTree>.NativeClassPtr, "m_AllPolys");
			PolyTree.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyTree>.NativeClassPtr, 100663358);
			PolyTree.NativeMethodInfoPtr_GetFirst_Public_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyTree>.NativeClassPtr, 100663359);
			PolyTree.NativeMethodInfoPtr_get_Total_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyTree>.NativeClassPtr, 100663360);
			PolyTree.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyTree>.NativeClassPtr, 100663361);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004CCC File Offset: 0x00002ECC
		public PolyTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004CD8 File Offset: 0x00002ED8
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004D0C File Offset: 0x00002F0C
		public unsafe List<PolyNode> m_AllPolys
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyTree.NativeFieldInfoPtr_m_AllPolys);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PolyNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyTree.NativeFieldInfoPtr_m_AllPolys), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_AllPolys;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_GetFirst_Public_PolyNode_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_get_Total_Public_get_Int32_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
