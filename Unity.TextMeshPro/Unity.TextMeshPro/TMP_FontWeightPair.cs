using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace TMPro
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public sealed class TMP_FontWeightPair : ValueType
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x0001CAF0 File Offset: 0x0001ACF0
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_FontWeightPair()
		{
			Il2CppClassPointerStore<TMP_FontWeightPair>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_FontWeightPair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_FontWeightPair>.NativeClassPtr);
			TMP_FontWeightPair.NativeFieldInfoPtr_regularTypeface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontWeightPair>.NativeClassPtr, "regularTypeface");
			TMP_FontWeightPair.NativeFieldInfoPtr_italicTypeface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontWeightPair>.NativeClassPtr, "italicTypeface");
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00003C5C File Offset: 0x00001E5C
		public TMP_FontWeightPair(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001CB48 File Offset: 0x0001AD48
		public TMP_FontWeightPair()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_FontWeightPair>.NativeClassPtr))
		{
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001CB90 File Offset: 0x0001AD90
		public unsafe TMP_FontAsset regularTypeface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontWeightPair.NativeFieldInfoPtr_regularTypeface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontWeightPair.NativeFieldInfoPtr_regularTypeface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001CBB8 File Offset: 0x0001ADB8
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001CBEC File Offset: 0x0001ADEC
		public unsafe TMP_FontAsset italicTypeface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontWeightPair.NativeFieldInfoPtr_italicTypeface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_FontWeightPair.NativeFieldInfoPtr_italicTypeface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400045D RID: 1117
		private static readonly IntPtr NativeFieldInfoPtr_regularTypeface;

		// Token: 0x0400045E RID: 1118
		private static readonly IntPtr NativeFieldInfoPtr_italicTypeface;
	}
}
