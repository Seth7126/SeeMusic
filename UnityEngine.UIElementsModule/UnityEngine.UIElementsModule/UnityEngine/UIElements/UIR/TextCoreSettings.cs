using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200031F RID: 799
	[StructLayout(2)]
	public struct TextCoreSettings
	{
		// Token: 0x06002A43 RID: 10819 RVA: 0x000C6AF0 File Offset: 0x000C4CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667721, XrefRangeEnd = 667725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x000C6B48 File Offset: 0x000C4D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 667725, RefRangeEnd = 667726, XrefRangeStart = 667725, XrefRangeEnd = 667725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TextCoreSettings other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextCoreSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x000C6B9C File Offset: 0x000C4D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667726, XrefRangeEnd = 667733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextCoreSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x000C6BE0 File Offset: 0x000C4DE0
		// Note: this type is marked as 'beforefieldinit'.
		static TextCoreSettings()
		{
			Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "TextCoreSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr);
			TextCoreSettings.NativeFieldInfoPtr_faceColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "faceColor");
			TextCoreSettings.NativeFieldInfoPtr_outlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "outlineColor");
			TextCoreSettings.NativeFieldInfoPtr_outlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "outlineWidth");
			TextCoreSettings.NativeFieldInfoPtr_underlayColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "underlayColor");
			TextCoreSettings.NativeFieldInfoPtr_underlayOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "underlayOffset");
			TextCoreSettings.NativeFieldInfoPtr_underlaySoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, "underlaySoftness");
			TextCoreSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, 100668127);
			TextCoreSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextCoreSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, 100668128);
			TextCoreSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, 100668129);
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x000C6CC4 File Offset: 0x000C4EC4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextCoreSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x04001D86 RID: 7558
		private static readonly IntPtr NativeFieldInfoPtr_faceColor;

		// Token: 0x04001D87 RID: 7559
		private static readonly IntPtr NativeFieldInfoPtr_outlineColor;

		// Token: 0x04001D88 RID: 7560
		private static readonly IntPtr NativeFieldInfoPtr_outlineWidth;

		// Token: 0x04001D89 RID: 7561
		private static readonly IntPtr NativeFieldInfoPtr_underlayColor;

		// Token: 0x04001D8A RID: 7562
		private static readonly IntPtr NativeFieldInfoPtr_underlayOffset;

		// Token: 0x04001D8B RID: 7563
		private static readonly IntPtr NativeFieldInfoPtr_underlaySoftness;

		// Token: 0x04001D8C RID: 7564
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D8D RID: 7565
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextCoreSettings_0;

		// Token: 0x04001D8E RID: 7566
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001D8F RID: 7567
		[FieldOffset(0)]
		public Color faceColor;

		// Token: 0x04001D90 RID: 7568
		[FieldOffset(16)]
		public Color outlineColor;

		// Token: 0x04001D91 RID: 7569
		[FieldOffset(32)]
		public float outlineWidth;

		// Token: 0x04001D92 RID: 7570
		[FieldOffset(36)]
		public Color underlayColor;

		// Token: 0x04001D93 RID: 7571
		[FieldOffset(52)]
		public Vector2 underlayOffset;

		// Token: 0x04001D94 RID: 7572
		[FieldOffset(60)]
		public float underlaySoftness;
	}
}
