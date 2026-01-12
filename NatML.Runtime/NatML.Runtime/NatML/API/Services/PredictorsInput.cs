using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using NatML.API.Types;

namespace NatML.API.Services
{
	// Token: 0x02000056 RID: 86
	public sealed class PredictorsInput : Object
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x0001419C File Offset: 0x0001239C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictorsInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000141E8 File Offset: 0x000123E8
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorsInput()
		{
			Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "PredictorsInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr);
			PredictorsInput.NativeFieldInfoPtr_mine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, "mine");
			PredictorsInput.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, "status");
			PredictorsInput.NativeFieldInfoPtr_query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, "query");
			PredictorsInput.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, "offset");
			PredictorsInput.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, "count");
			PredictorsInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorsInput>.NativeClassPtr, 100663649);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00002833 File Offset: 0x00000A33
		public PredictorsInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00014290 File Offset: 0x00012490
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x000142C2 File Offset: 0x000124C2
		public Nullable<bool> mine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_mine);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_mine), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000142F8 File Offset: 0x000124F8
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0001432A File Offset: 0x0001252A
		public Nullable<PredictorStatus> status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_status);
				return new Nullable<PredictorStatus>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<PredictorStatus>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_status), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<PredictorStatus>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00014360 File Offset: 0x00012560
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00014389 File Offset: 0x00012589
		public unsafe string query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_query);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_query), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x000143B0 File Offset: 0x000125B0
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x000143E2 File Offset: 0x000125E2
		public Nullable<int> offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_offset);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_offset), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00014418 File Offset: 0x00012618
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0001444A File Offset: 0x0001264A
		public Nullable<int> count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_count);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorsInput.NativeFieldInfoPtr_count), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_mine;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_query;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_offset;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
