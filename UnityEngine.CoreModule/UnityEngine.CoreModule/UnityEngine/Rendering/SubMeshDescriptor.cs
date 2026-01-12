using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000827 RID: 2087
	[StructLayout(2)]
	public struct SubMeshDescriptor
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06002A51 RID: 10833 RVA: 0x00086810 File Offset: 0x00084A10
		// (set) Token: 0x06002A5B RID: 10843 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe Bounds bounds
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x00086854 File Offset: 0x00084A54
		// (set) Token: 0x06002A5C RID: 10844 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe MeshTopology topology
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_topology_Public_get_MeshTopology_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06002A53 RID: 10835 RVA: 0x00086898 File Offset: 0x00084A98
		// (set) Token: 0x06002A5D RID: 10845 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe int indexStart
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_indexStart_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x000868DC File Offset: 0x00084ADC
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe int indexCount
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x00086920 File Offset: 0x00084B20
		// (set) Token: 0x06002A5F RID: 10847 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe int baseVertex
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_baseVertex_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x00086964 File Offset: 0x00084B64
		// (set) Token: 0x06002A60 RID: 10848 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe int firstVertex
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_firstVertex_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x000869A8 File Offset: 0x00084BA8
		// (set) Token: 0x06002A61 RID: 10849 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe int vertexCount
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000869EC File Offset: 0x00084BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840974, XrefRangeEnd = 841011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubMeshDescriptor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x00086A28 File Offset: 0x00084C28
		// Note: this type is marked as 'beforefieldinit'.
		static SubMeshDescriptor()
		{
			Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SubMeshDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr);
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Bounds_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<bounds>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_MeshTopology_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<topology>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<indexStart>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<indexCount>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<baseVertex>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<firstVertex>k__BackingField");
			SubMeshDescriptor.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, "<vertexCount>k__BackingField");
			SubMeshDescriptor.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666369);
			SubMeshDescriptor.NativeMethodInfoPtr_get_topology_Public_get_MeshTopology_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666370);
			SubMeshDescriptor.NativeMethodInfoPtr_get_indexStart_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666371);
			SubMeshDescriptor.NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666372);
			SubMeshDescriptor.NativeMethodInfoPtr_get_baseVertex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666373);
			SubMeshDescriptor.NativeMethodInfoPtr_get_firstVertex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666374);
			SubMeshDescriptor.NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666375);
			SubMeshDescriptor.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, 100666376);
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x00086B84 File Offset: 0x00084D84
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SubMeshDescriptor>.NativeClassPtr, ref this));
		}

		// Token: 0x04001987 RID: 6535
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Bounds_0;

		// Token: 0x04001988 RID: 6536
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshTopology_0;

		// Token: 0x04001989 RID: 6537
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400198A RID: 6538
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400198B RID: 6539
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x0400198C RID: 6540
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x0400198D RID: 6541
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

		// Token: 0x0400198E RID: 6542
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x0400198F RID: 6543
		private static readonly IntPtr NativeMethodInfoPtr_get_topology_Public_get_MeshTopology_0;

		// Token: 0x04001990 RID: 6544
		private static readonly IntPtr NativeMethodInfoPtr_get_indexStart_Public_get_Int32_0;

		// Token: 0x04001991 RID: 6545
		private static readonly IntPtr NativeMethodInfoPtr_get_indexCount_Public_get_Int32_0;

		// Token: 0x04001992 RID: 6546
		private static readonly IntPtr NativeMethodInfoPtr_get_baseVertex_Public_get_Int32_0;

		// Token: 0x04001993 RID: 6547
		private static readonly IntPtr NativeMethodInfoPtr_get_firstVertex_Public_get_Int32_0;

		// Token: 0x04001994 RID: 6548
		private static readonly IntPtr NativeMethodInfoPtr_get_vertexCount_Public_get_Int32_0;

		// Token: 0x04001995 RID: 6549
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001996 RID: 6550
		[FieldOffset(0)]
		public Bounds field_Private_Bounds_0;

		// Token: 0x04001997 RID: 6551
		[FieldOffset(24)]
		public MeshTopology field_Private_MeshTopology_0;

		// Token: 0x04001998 RID: 6552
		[FieldOffset(28)]
		public int field_Private_Int32_0;

		// Token: 0x04001999 RID: 6553
		[FieldOffset(32)]
		public int field_Private_Int32_1;

		// Token: 0x0400199A RID: 6554
		[FieldOffset(36)]
		public int field_Private_Int32_2;

		// Token: 0x0400199B RID: 6555
		[FieldOffset(40)]
		public int field_Private_Int32_3;

		// Token: 0x0400199C RID: 6556
		[FieldOffset(44)]
		public int field_Private_Int32_4;
	}
}
