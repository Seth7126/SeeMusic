using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000332 RID: 818
	public class MeshHandle : LinkedPoolItem<MeshHandle>
	{
		// Token: 0x06002B67 RID: 11111 RVA: 0x000CB428 File Offset: 0x000C9628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668797, XrefRangeEnd = 668800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshHandle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000CB474 File Offset: 0x000C9674
		// Note: this type is marked as 'beforefieldinit'.
		static MeshHandle()
		{
			Il2CppClassPointerStore<MeshHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "MeshHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr);
			MeshHandle.NativeFieldInfoPtr_allocVerts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "allocVerts");
			MeshHandle.NativeFieldInfoPtr_allocIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "allocIndices");
			MeshHandle.NativeFieldInfoPtr_triangleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "triangleCount");
			MeshHandle.NativeFieldInfoPtr_allocPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "allocPage");
			MeshHandle.NativeFieldInfoPtr_allocTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "allocTime");
			MeshHandle.NativeFieldInfoPtr_updateAllocID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, "updateAllocID");
			MeshHandle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshHandle>.NativeClassPtr, 100668221);
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000CB530 File Offset: 0x000C9730
		public MeshHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x000CB53C File Offset: 0x000C973C
		// (set) Token: 0x06002B6B RID: 11115 RVA: 0x000CB56E File Offset: 0x000C976E
		public Alloc allocVerts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocVerts);
				return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocVerts), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x000CB5A4 File Offset: 0x000C97A4
		// (set) Token: 0x06002B6D RID: 11117 RVA: 0x000CB5D6 File Offset: 0x000C97D6
		public Alloc allocIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocIndices);
				return new Alloc(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Alloc>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Alloc>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x000CB60C File Offset: 0x000C980C
		// (set) Token: 0x06002B6F RID: 11119 RVA: 0x000CB634 File Offset: 0x000C9834
		public unsafe uint triangleCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_triangleCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_triangleCount)) = value;
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06002B70 RID: 11120 RVA: 0x000CB658 File Offset: 0x000C9858
		// (set) Token: 0x06002B71 RID: 11121 RVA: 0x000CB68C File Offset: 0x000C988C
		public unsafe Page allocPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocPage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Page>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocPage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x000CB6B4 File Offset: 0x000C98B4
		// (set) Token: 0x06002B73 RID: 11123 RVA: 0x000CB6DC File Offset: 0x000C98DC
		public unsafe uint allocTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_allocTime)) = value;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x000CB700 File Offset: 0x000C9900
		// (set) Token: 0x06002B75 RID: 11125 RVA: 0x000CB728 File Offset: 0x000C9928
		public unsafe uint updateAllocID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_updateAllocID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshHandle.NativeFieldInfoPtr_updateAllocID)) = value;
			}
		}

		// Token: 0x04001E53 RID: 7763
		private static readonly IntPtr NativeFieldInfoPtr_allocVerts;

		// Token: 0x04001E54 RID: 7764
		private static readonly IntPtr NativeFieldInfoPtr_allocIndices;

		// Token: 0x04001E55 RID: 7765
		private static readonly IntPtr NativeFieldInfoPtr_triangleCount;

		// Token: 0x04001E56 RID: 7766
		private static readonly IntPtr NativeFieldInfoPtr_allocPage;

		// Token: 0x04001E57 RID: 7767
		private static readonly IntPtr NativeFieldInfoPtr_allocTime;

		// Token: 0x04001E58 RID: 7768
		private static readonly IntPtr NativeFieldInfoPtr_updateAllocID;

		// Token: 0x04001E59 RID: 7769
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
