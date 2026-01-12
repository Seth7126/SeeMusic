using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A3 RID: 1699
	public sealed class DebuggableAttribute : Attribute
	{
		// Token: 0x060052CA RID: 21194 RVA: 0x001BF0DC File Offset: 0x001BD2DC
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggableAttribute(DebuggableAttribute.DebuggingModes modes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggableAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref modes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggableAttribute.NativeMethodInfoPtr__ctor_Public_Void_DebuggingModes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x001BF13C File Offset: 0x001BD33C
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggableAttribute()
		{
			Il2CppClassPointerStore<DebuggableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggableAttribute>.NativeClassPtr);
			DebuggableAttribute.NativeFieldInfoPtr_m_debuggingModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggableAttribute>.NativeClassPtr, "m_debuggingModes");
			DebuggableAttribute.NativeMethodInfoPtr__ctor_Public_Void_DebuggingModes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggableAttribute>.NativeClassPtr, 100674308);
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060052CD RID: 21197 RVA: 0x001BF194 File Offset: 0x001BD394
		// (set) Token: 0x060052CE RID: 21198 RVA: 0x001BF1BC File Offset: 0x001BD3BC
		public unsafe DebuggableAttribute.DebuggingModes m_debuggingModes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggableAttribute.NativeFieldInfoPtr_m_debuggingModes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggableAttribute.NativeFieldInfoPtr_m_debuggingModes)) = value;
			}
		}

		// Token: 0x04004603 RID: 17923
		private static readonly IntPtr NativeFieldInfoPtr_m_debuggingModes;

		// Token: 0x04004604 RID: 17924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebuggingModes_0;

		// Token: 0x020006A4 RID: 1700
		[Flags]
		public enum DebuggingModes
		{
			// Token: 0x04004606 RID: 17926
			None = 0,
			// Token: 0x04004607 RID: 17927
			Default = 1,
			// Token: 0x04004608 RID: 17928
			DisableOptimizations = 256,
			// Token: 0x04004609 RID: 17929
			IgnoreSymbolStoreSequencePoints = 2,
			// Token: 0x0400460A RID: 17930
			EnableEditAndContinue = 4
		}
	}
}
