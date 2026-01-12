using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class Prediction : Object
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00004804 File Offset: 0x00002A04
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Prediction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Prediction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Prediction.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004850 File Offset: 0x00002A50
		// Note: this type is marked as 'beforefieldinit'.
		static Prediction()
		{
			Il2CppClassPointerStore<Prediction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "Prediction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Prediction>.NativeClassPtr);
			Prediction.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Prediction>.NativeClassPtr, "id");
			Prediction.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Prediction>.NativeClassPtr, "tag");
			Prediction.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Prediction>.NativeClassPtr, "type");
			Prediction.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Prediction>.NativeClassPtr, "created");
			Prediction.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Prediction>.NativeClassPtr, 100663332);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000025B8 File Offset: 0x000007B8
		public Prediction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000048E4 File Offset: 0x00002AE4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000490D File Offset: 0x00002B0D
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004934 File Offset: 0x00002B34
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000495D File Offset: 0x00002B5D
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004984 File Offset: 0x00002B84
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000049AC File Offset: 0x00002BAC
		public unsafe PredictorType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000049D0 File Offset: 0x00002BD0
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000049F8 File Offset: 0x00002BF8
		public unsafe DateTime created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_created);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Prediction.NativeFieldInfoPtr_created)) = value;
			}
		}

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
