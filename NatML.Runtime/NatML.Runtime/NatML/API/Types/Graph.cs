using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public sealed class Graph : Object
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x00010260 File Offset: 0x0000E460
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Graph()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Graph>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graph.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000102AC File Offset: 0x0000E4AC
		// Note: this type is marked as 'beforefieldinit'.
		static Graph()
		{
			Il2CppClassPointerStore<Graph>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "Graph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Graph>.NativeClassPtr);
			Graph.NativeFieldInfoPtr_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "variant");
			Graph.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "format");
			Graph.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "status");
			Graph.NativeFieldInfoPtr_encrypted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "encrypted");
			Graph.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "created");
			Graph.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graph>.NativeClassPtr, "error");
			Graph.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graph>.NativeClassPtr, 100663612);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00002833 File Offset: 0x00000A33
		public Graph(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00010368 File Offset: 0x0000E568
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x00010391 File Offset: 0x0000E591
		public unsafe string variant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_variant);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_variant), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000103B8 File Offset: 0x0000E5B8
		// (set) Token: 0x060002FA RID: 762 RVA: 0x000103E0 File Offset: 0x0000E5E0
		public unsafe GraphFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00010404 File Offset: 0x0000E604
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0001042C File Offset: 0x0000E62C
		public unsafe GraphStatus status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00010450 File Offset: 0x0000E650
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00010478 File Offset: 0x0000E678
		public unsafe bool encrypted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_encrypted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_encrypted)) = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0001049C File Offset: 0x0000E69C
		// (set) Token: 0x06000300 RID: 768 RVA: 0x000104C5 File Offset: 0x0000E6C5
		public unsafe string created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_created);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_created), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000301 RID: 769 RVA: 0x000104EC File Offset: 0x0000E6EC
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00010515 File Offset: 0x0000E715
		public unsafe string error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_error);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Graph.NativeFieldInfoPtr_error), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_variant;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_encrypted;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr_error;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
