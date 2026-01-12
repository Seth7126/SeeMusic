using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001C9 RID: 457
	public static class AppContextSwitches : Object
	{
		// Token: 0x060015C2 RID: 5570 RVA: 0x00085F44 File Offset: 0x00084144
		// Note: this type is marked as 'beforefieldinit'.
		static AppContextSwitches()
		{
			Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AppContextSwitches");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr);
			AppContextSwitches.NativeFieldInfoPtr_SetActorAsReferenceWhenCopyingClaimsIdentity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr, "SetActorAsReferenceWhenCopyingClaimsIdentity");
			AppContextSwitches.NativeFieldInfoPtr_EnforceJapaneseEraYearRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr, "EnforceJapaneseEraYearRanges");
			AppContextSwitches.NativeFieldInfoPtr_FormatJapaneseFirstYearAsANumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr, "FormatJapaneseFirstYearAsANumber");
			AppContextSwitches.NativeFieldInfoPtr_EnforceLegacyJapaneseDateParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppContextSwitches>.NativeClassPtr, "EnforceLegacyJapaneseDateParsing");
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x0000215C File Offset: 0x0000035C
		public AppContextSwitches(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00085FC4 File Offset: 0x000841C4
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x00085FE2 File Offset: 0x000841E2
		public unsafe static bool SetActorAsReferenceWhenCopyingClaimsIdentity
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AppContextSwitches.NativeFieldInfoPtr_SetActorAsReferenceWhenCopyingClaimsIdentity, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppContextSwitches.NativeFieldInfoPtr_SetActorAsReferenceWhenCopyingClaimsIdentity, (void*)(&value));
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00085FF4 File Offset: 0x000841F4
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00086012 File Offset: 0x00084212
		public unsafe static bool EnforceJapaneseEraYearRanges
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AppContextSwitches.NativeFieldInfoPtr_EnforceJapaneseEraYearRanges, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppContextSwitches.NativeFieldInfoPtr_EnforceJapaneseEraYearRanges, (void*)(&value));
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00086024 File Offset: 0x00084224
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x00086042 File Offset: 0x00084242
		public unsafe static bool FormatJapaneseFirstYearAsANumber
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AppContextSwitches.NativeFieldInfoPtr_FormatJapaneseFirstYearAsANumber, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppContextSwitches.NativeFieldInfoPtr_FormatJapaneseFirstYearAsANumber, (void*)(&value));
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00086054 File Offset: 0x00084254
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00086072 File Offset: 0x00084272
		public unsafe static bool EnforceLegacyJapaneseDateParsing
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AppContextSwitches.NativeFieldInfoPtr_EnforceLegacyJapaneseDateParsing, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppContextSwitches.NativeFieldInfoPtr_EnforceLegacyJapaneseDateParsing, (void*)(&value));
			}
		}

		// Token: 0x04001415 RID: 5141
		private static readonly IntPtr NativeFieldInfoPtr_SetActorAsReferenceWhenCopyingClaimsIdentity;

		// Token: 0x04001416 RID: 5142
		private static readonly IntPtr NativeFieldInfoPtr_EnforceJapaneseEraYearRanges;

		// Token: 0x04001417 RID: 5143
		private static readonly IntPtr NativeFieldInfoPtr_FormatJapaneseFirstYearAsANumber;

		// Token: 0x04001418 RID: 5144
		private static readonly IntPtr NativeFieldInfoPtr_EnforceLegacyJapaneseDateParsing;
	}
}
