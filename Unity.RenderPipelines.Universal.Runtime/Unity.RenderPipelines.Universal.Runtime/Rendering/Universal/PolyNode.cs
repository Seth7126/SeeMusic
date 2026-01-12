using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000010 RID: 16
	public class PolyNode : Object
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00004D34 File Offset: 0x00002F34
		[CallerCount(0)]
		public unsafe bool IsHoleNode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_IsHoleNode_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004D84 File Offset: 0x00002F84
		public unsafe int ChildCount
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 720337, RefRangeEnd = 720348, XrefRangeStart = 720336, XrefRangeEnd = 720337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_ChildCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public unsafe List<IntPoint> Contour
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_Contour_Public_get_List_1_IntPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr3) : null;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004E2C File Offset: 0x0000302C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 720353, RefRangeEnd = 720356, XrefRangeStart = 720348, XrefRangeEnd = 720353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChild(PolyNode Child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_AddChild_Internal_Void_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004E88 File Offset: 0x00003088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720356, XrefRangeEnd = 720362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PolyNode GetNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_GetNext_Public_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr3) : null;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004EE0 File Offset: 0x000030E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 720367, RefRangeEnd = 720369, XrefRangeStart = 720362, XrefRangeEnd = 720367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PolyNode GetNextSiblingUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_GetNextSiblingUp_Internal_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr3) : null;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004F38 File Offset: 0x00003138
		public unsafe List<PolyNode> Childs
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_Childs_Public_get_List_1_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<PolyNode>>(intPtr3) : null;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004F90 File Offset: 0x00003190
		public unsafe PolyNode Parent
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_Parent_Public_get_PolyNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr3) : null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004FE8 File Offset: 0x000031E8
		public unsafe bool IsHole
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_IsHole_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005038 File Offset: 0x00003238
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00005088 File Offset: 0x00003288
		public unsafe bool IsOpen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000050DC File Offset: 0x000032DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 720385, RefRangeEnd = 720389, XrefRangeStart = 720369, XrefRangeEnd = 720385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PolyNode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PolyNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PolyNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005128 File Offset: 0x00003328
		// Note: this type is marked as 'beforefieldinit'.
		static PolyNode()
		{
			Il2CppClassPointerStore<PolyNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PolyNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PolyNode>.NativeClassPtr);
			PolyNode.NativeFieldInfoPtr_m_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_Parent");
			PolyNode.NativeFieldInfoPtr_m_polygon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_polygon");
			PolyNode.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_Index");
			PolyNode.NativeFieldInfoPtr_m_jointype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_jointype");
			PolyNode.NativeFieldInfoPtr_m_endtype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_endtype");
			PolyNode.NativeFieldInfoPtr_m_Childs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "m_Childs");
			PolyNode.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, "<IsOpen>k__BackingField");
			PolyNode.NativeMethodInfoPtr_IsHoleNode_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663362);
			PolyNode.NativeMethodInfoPtr_get_ChildCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663363);
			PolyNode.NativeMethodInfoPtr_get_Contour_Public_get_List_1_IntPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663364);
			PolyNode.NativeMethodInfoPtr_AddChild_Internal_Void_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663365);
			PolyNode.NativeMethodInfoPtr_GetNext_Public_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663366);
			PolyNode.NativeMethodInfoPtr_GetNextSiblingUp_Internal_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663367);
			PolyNode.NativeMethodInfoPtr_get_Childs_Public_get_List_1_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663368);
			PolyNode.NativeMethodInfoPtr_get_Parent_Public_get_PolyNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663369);
			PolyNode.NativeMethodInfoPtr_get_IsHole_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663370);
			PolyNode.NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663371);
			PolyNode.NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663372);
			PolyNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PolyNode>.NativeClassPtr, 100663373);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PolyNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000052D4 File Offset: 0x000034D4
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00005308 File Offset: 0x00003508
		public unsafe PolyNode m_Parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PolyNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005330 File Offset: 0x00003530
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005364 File Offset: 0x00003564
		public unsafe List<IntPoint> m_polygon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_polygon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntPoint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_polygon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000538C File Offset: 0x0000358C
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000053B4 File Offset: 0x000035B4
		public unsafe int m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000053D8 File Offset: 0x000035D8
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00005400 File Offset: 0x00003600
		public unsafe JoinType m_jointype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_jointype);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_jointype)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005424 File Offset: 0x00003624
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000544C File Offset: 0x0000364C
		public unsafe EndType m_endtype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_endtype);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_endtype)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005470 File Offset: 0x00003670
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000054A4 File Offset: 0x000036A4
		public unsafe List<PolyNode> m_Childs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Childs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PolyNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_m_Childs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000054CC File Offset: 0x000036CC
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000054F4 File Offset: 0x000036F4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PolyNode.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_m_Parent;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_m_polygon;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_m_jointype;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_m_endtype;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeFieldInfoPtr_m_Childs;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_IsHoleNode_Private_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildCount_Public_get_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_Contour_Public_get_List_1_IntPoint_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_AddChild_Internal_Void_PolyNode_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Public_PolyNode_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_GetNextSiblingUp_Internal_PolyNode_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_Childs_Public_get_List_1_PolyNode_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_get_PolyNode_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_get_IsHole_Public_get_Boolean_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOpen_Public_get_Boolean_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_set_IsOpen_Public_set_Void_Boolean_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
