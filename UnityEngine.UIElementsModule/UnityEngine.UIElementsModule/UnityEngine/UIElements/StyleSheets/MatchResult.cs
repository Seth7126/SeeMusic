using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200036A RID: 874
	public sealed class MatchResult : ValueType
	{
		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x000DD0C4 File Offset: 0x000DB2C4
		public unsafe bool success
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 675856, RefRangeEnd = 675857, XrefRangeStart = 675856, XrefRangeEnd = 675856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatchResult.NativeMethodInfoPtr_get_success_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x000DD11C File Offset: 0x000DB31C
		// Note: this type is marked as 'beforefieldinit'.
		static MatchResult()
		{
			Il2CppClassPointerStore<MatchResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "MatchResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MatchResult>.NativeClassPtr);
			MatchResult.NativeFieldInfoPtr_errorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchResult>.NativeClassPtr, "errorCode");
			MatchResult.NativeFieldInfoPtr_errorValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchResult>.NativeClassPtr, "errorValue");
			MatchResult.NativeMethodInfoPtr_get_success_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatchResult>.NativeClassPtr, 100668604);
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0000679C File Offset: 0x0000499C
		public MatchResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000DD188 File Offset: 0x000DB388
		public MatchResult()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MatchResult>.NativeClassPtr))
		{
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x000DD19C File Offset: 0x000DB39C
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x000DD1C4 File Offset: 0x000DB3C4
		public unsafe MatchResultErrorCode errorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatchResult.NativeFieldInfoPtr_errorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatchResult.NativeFieldInfoPtr_errorCode)) = value;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x000DD1E8 File Offset: 0x000DB3E8
		// (set) Token: 0x06002F39 RID: 12089 RVA: 0x000DD211 File Offset: 0x000DB411
		public unsafe string errorValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatchResult.NativeFieldInfoPtr_errorValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MatchResult.NativeFieldInfoPtr_errorValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002177 RID: 8567
		private static readonly IntPtr NativeFieldInfoPtr_errorCode;

		// Token: 0x04002178 RID: 8568
		private static readonly IntPtr NativeFieldInfoPtr_errorValue;

		// Token: 0x04002179 RID: 8569
		private static readonly IntPtr NativeMethodInfoPtr_get_success_Public_get_Boolean_0;
	}
}
