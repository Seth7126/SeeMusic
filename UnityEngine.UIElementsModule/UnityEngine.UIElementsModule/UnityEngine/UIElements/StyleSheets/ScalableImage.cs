using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200035A RID: 858
	[Serializable]
	public sealed class ScalableImage : ValueType
	{
		// Token: 0x06002E8A RID: 11914 RVA: 0x000D9EA8 File Offset: 0x000D80A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674746, XrefRangeEnd = 674776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScalableImage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000D9EF8 File Offset: 0x000D80F8
		// Note: this type is marked as 'beforefieldinit'.
		static ScalableImage()
		{
			Il2CppClassPointerStore<ScalableImage>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "ScalableImage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScalableImage>.NativeClassPtr);
			ScalableImage.NativeFieldInfoPtr_normalImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScalableImage>.NativeClassPtr, "normalImage");
			ScalableImage.NativeFieldInfoPtr_highResolutionImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScalableImage>.NativeClassPtr, "highResolutionImage");
			ScalableImage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScalableImage>.NativeClassPtr, 100668535);
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x0000679C File Offset: 0x0000499C
		public ScalableImage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000D9F64 File Offset: 0x000D8164
		public ScalableImage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScalableImage>.NativeClassPtr))
		{
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06002E8E RID: 11918 RVA: 0x000D9F78 File Offset: 0x000D8178
		// (set) Token: 0x06002E8F RID: 11919 RVA: 0x000D9FAC File Offset: 0x000D81AC
		public unsafe Texture2D normalImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScalableImage.NativeFieldInfoPtr_normalImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScalableImage.NativeFieldInfoPtr_normalImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x000D9FD4 File Offset: 0x000D81D4
		// (set) Token: 0x06002E91 RID: 11921 RVA: 0x000DA008 File Offset: 0x000D8208
		public unsafe Texture2D highResolutionImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScalableImage.NativeFieldInfoPtr_highResolutionImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScalableImage.NativeFieldInfoPtr_highResolutionImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040020FB RID: 8443
		private static readonly IntPtr NativeFieldInfoPtr_normalImage;

		// Token: 0x040020FC RID: 8444
		private static readonly IntPtr NativeFieldInfoPtr_highResolutionImage;

		// Token: 0x040020FD RID: 8445
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
