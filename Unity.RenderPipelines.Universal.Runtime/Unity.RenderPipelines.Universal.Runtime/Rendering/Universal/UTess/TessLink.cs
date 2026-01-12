using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001EE RID: 494
	public sealed class TessLink : ValueType
	{
		// Token: 0x0600203C RID: 8252 RVA: 0x0008BAA0 File Offset: 0x00089CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748101, XrefRangeEnd = 748106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TessLink CreateLink(int count, Allocator allocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessLink.NativeMethodInfoPtr_CreateLink_Internal_Static_TessLink_Int32_Allocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new TessLink(intPtr);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x0008BB04 File Offset: 0x00089D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748106, XrefRangeEnd = 748111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyLink(TessLink link)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(link));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessLink.NativeMethodInfoPtr_DestroyLink_Internal_Static_Void_TessLink_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x0008BB54 File Offset: 0x00089D54
		[CallerCount(0)]
		public unsafe int Find(int x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessLink.NativeMethodInfoPtr_Find_Internal_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x0008BBBC File Offset: 0x00089DBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748111, RefRangeEnd = 748112, XrefRangeStart = 748111, XrefRangeEnd = 748111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Link(int x, int y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TessLink.NativeMethodInfoPtr_Link_Internal_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x0008BC28 File Offset: 0x00089E28
		// Note: this type is marked as 'beforefieldinit'.
		static TessLink()
		{
			Il2CppClassPointerStore<TessLink>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "TessLink");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TessLink>.NativeClassPtr);
			TessLink.NativeFieldInfoPtr_roots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TessLink>.NativeClassPtr, "roots");
			TessLink.NativeFieldInfoPtr_ranks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TessLink>.NativeClassPtr, "ranks");
			TessLink.NativeMethodInfoPtr_CreateLink_Internal_Static_TessLink_Int32_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessLink>.NativeClassPtr, 100666028);
			TessLink.NativeMethodInfoPtr_DestroyLink_Internal_Static_Void_TessLink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessLink>.NativeClassPtr, 100666029);
			TessLink.NativeMethodInfoPtr_Find_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessLink>.NativeClassPtr, 100666030);
			TessLink.NativeMethodInfoPtr_Link_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TessLink>.NativeClassPtr, 100666031);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x0001105C File Offset: 0x0000F25C
		public TessLink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x0008BCD0 File Offset: 0x00089ED0
		public TessLink()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TessLink>.NativeClassPtr))
		{
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0008BCE4 File Offset: 0x00089EE4
		// (set) Token: 0x06002044 RID: 8260 RVA: 0x0008BD16 File Offset: 0x00089F16
		public NativeArray<int> roots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TessLink.NativeFieldInfoPtr_roots);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TessLink.NativeFieldInfoPtr_roots), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x0008BD4C File Offset: 0x00089F4C
		// (set) Token: 0x06002046 RID: 8262 RVA: 0x0008BD7E File Offset: 0x00089F7E
		public NativeArray<int> ranks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TessLink.NativeFieldInfoPtr_ranks);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TessLink.NativeFieldInfoPtr_ranks), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400167B RID: 5755
		private static readonly IntPtr NativeFieldInfoPtr_roots;

		// Token: 0x0400167C RID: 5756
		private static readonly IntPtr NativeFieldInfoPtr_ranks;

		// Token: 0x0400167D RID: 5757
		private static readonly IntPtr NativeMethodInfoPtr_CreateLink_Internal_Static_TessLink_Int32_Allocator_0;

		// Token: 0x0400167E RID: 5758
		private static readonly IntPtr NativeMethodInfoPtr_DestroyLink_Internal_Static_Void_TessLink_0;

		// Token: 0x0400167F RID: 5759
		private static readonly IntPtr NativeMethodInfoPtr_Find_Internal_Int32_Int32_0;

		// Token: 0x04001680 RID: 5760
		private static readonly IntPtr NativeMethodInfoPtr_Link_Internal_Void_Int32_Int32_0;
	}
}
