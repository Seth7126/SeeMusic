using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public sealed class Predictor : Object
	{
		// Token: 0x06000354 RID: 852 RVA: 0x0001118C File Offset: 0x0000F38C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Predictor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Predictor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Predictor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000111D8 File Offset: 0x0000F3D8
		// Note: this type is marked as 'beforefieldinit'.
		static Predictor()
		{
			Il2CppClassPointerStore<Predictor>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "Predictor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Predictor>.NativeClassPtr);
			Predictor.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "tag");
			Predictor.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "owner");
			Predictor.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "name");
			Predictor.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "description");
			Predictor.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "status");
			Predictor.NativeFieldInfoPtr_access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "access");
			Predictor.NativeFieldInfoPtr_graphs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "graphs");
			Predictor.NativeFieldInfoPtr_license = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "license");
			Predictor.NativeFieldInfoPtr_topics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "topics");
			Predictor.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "created");
			Predictor.NativeFieldInfoPtr_media = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "media");
			Predictor.NativeFieldInfoPtr_labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "labels");
			Predictor.NativeFieldInfoPtr_normalization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "normalization");
			Predictor.NativeFieldInfoPtr_aspectMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "aspectMode");
			Predictor.NativeFieldInfoPtr_audioFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Predictor>.NativeClassPtr, "audioFormat");
			Predictor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Predictor>.NativeClassPtr, 100663614);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002833 File Offset: 0x00000A33
		public Predictor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00011348 File Offset: 0x0000F548
		// (set) Token: 0x06000358 RID: 856 RVA: 0x00011371 File Offset: 0x0000F571
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00011398 File Offset: 0x0000F598
		// (set) Token: 0x0600035A RID: 858 RVA: 0x000113CC File Offset: 0x0000F5CC
		public unsafe Profile owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Profile>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600035B RID: 859 RVA: 0x000113F4 File Offset: 0x0000F5F4
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0001141D File Offset: 0x0000F61D
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00011444 File Offset: 0x0000F644
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0001146D File Offset: 0x0000F66D
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00011494 File Offset: 0x0000F694
		// (set) Token: 0x06000360 RID: 864 RVA: 0x000114BC File Offset: 0x0000F6BC
		public unsafe PredictorStatus status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000361 RID: 865 RVA: 0x000114E0 File Offset: 0x0000F6E0
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00011508 File Offset: 0x0000F708
		public unsafe AccessMode access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_access);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_access)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0001152C File Offset: 0x0000F72C
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00011560 File Offset: 0x0000F760
		public unsafe Il2CppReferenceArray<Graph> graphs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_graphs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Graph>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_graphs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00011588 File Offset: 0x0000F788
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000115B1 File Offset: 0x0000F7B1
		public unsafe string license
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_license);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_license), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000115D8 File Offset: 0x0000F7D8
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0001160C File Offset: 0x0000F80C
		public unsafe Il2CppStringArray topics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_topics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_topics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00011634 File Offset: 0x0000F834
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0001165D File Offset: 0x0000F85D
		public unsafe string created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_created);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_created), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00011684 File Offset: 0x0000F884
		// (set) Token: 0x0600036C RID: 876 RVA: 0x000116AD File Offset: 0x0000F8AD
		public unsafe string media
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_media);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_media), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000116D4 File Offset: 0x0000F8D4
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00011708 File Offset: 0x0000F908
		public unsafe Il2CppStringArray labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00011730 File Offset: 0x0000F930
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00011764 File Offset: 0x0000F964
		public unsafe Normalization normalization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_normalization);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Normalization>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_normalization), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0001178C File Offset: 0x0000F98C
		// (set) Token: 0x06000372 RID: 882 RVA: 0x000117BE File Offset: 0x0000F9BE
		public Nullable<AspectMode> aspectMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_aspectMode);
				return new Nullable<AspectMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<AspectMode>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_aspectMode), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<AspectMode>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000117F4 File Offset: 0x0000F9F4
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00011828 File Offset: 0x0000FA28
		public unsafe AudioFormat audioFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_audioFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioFormat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Predictor.NativeFieldInfoPtr_audioFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeFieldInfoPtr_access;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeFieldInfoPtr_graphs;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeFieldInfoPtr_license;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeFieldInfoPtr_topics;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_media;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_labels;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeFieldInfoPtr_normalization;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeFieldInfoPtr_aspectMode;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeFieldInfoPtr_audioFormat;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
