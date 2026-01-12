using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public sealed class PredictorSession : Object
	{
		// Token: 0x06000375 RID: 885 RVA: 0x00011850 File Offset: 0x0000FA50
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictorSession()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorSession.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0001189C File Offset: 0x0000FA9C
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorSession()
		{
			Il2CppClassPointerStore<PredictorSession>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "PredictorSession");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr);
			PredictorSession.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "id");
			PredictorSession.NativeFieldInfoPtr_predictor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "predictor");
			PredictorSession.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "graph");
			PredictorSession.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "format");
			PredictorSession.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "flags");
			PredictorSession.NativeFieldInfoPtr_fingerprint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "fingerprint");
			PredictorSession.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "created");
			PredictorSession.NativeFieldInfoPtr_secret = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, "secret");
			PredictorSession.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorSession>.NativeClassPtr, 100663615);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002833 File Offset: 0x00000A33
		public PredictorSession(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00011980 File Offset: 0x0000FB80
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000119A9 File Offset: 0x0000FBA9
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000119D0 File Offset: 0x0000FBD0
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00011A04 File Offset: 0x0000FC04
		public unsafe Predictor predictor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_predictor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predictor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_predictor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00011A2C File Offset: 0x0000FC2C
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00011A55 File Offset: 0x0000FC55
		public unsafe string graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_graph);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_graph), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00011A7C File Offset: 0x0000FC7C
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00011AA4 File Offset: 0x0000FCA4
		public unsafe GraphFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00011AC8 File Offset: 0x0000FCC8
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00011AF0 File Offset: 0x0000FCF0
		public unsafe int flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00011B14 File Offset: 0x0000FD14
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00011B3D File Offset: 0x0000FD3D
		public unsafe string fingerprint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_fingerprint);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_fingerprint), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00011B64 File Offset: 0x0000FD64
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00011B8D File Offset: 0x0000FD8D
		public unsafe string created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_created);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_created), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00011BB4 File Offset: 0x0000FDB4
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00011BDD File Offset: 0x0000FDDD
		public unsafe string secret
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_secret);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorSession.NativeFieldInfoPtr_secret), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_predictor;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeFieldInfoPtr_graph;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_fingerprint;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_secret;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
