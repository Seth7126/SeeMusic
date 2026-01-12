using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A6 RID: 1702
	public sealed class DebuggerBrowsableAttribute : Attribute
	{
		// Token: 0x060052CF RID: 21199 RVA: 0x001BF1E0 File Offset: 0x001BD3E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355834, XrefRangeEnd = 1355835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerBrowsableAttribute(DebuggerBrowsableState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerBrowsableAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerBrowsableAttribute.NativeMethodInfoPtr__ctor_Public_Void_DebuggerBrowsableState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x001BF240 File Offset: 0x001BD440
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerBrowsableAttribute()
		{
			Il2CppClassPointerStore<DebuggerBrowsableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerBrowsableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerBrowsableAttribute>.NativeClassPtr);
			DebuggerBrowsableAttribute.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerBrowsableAttribute>.NativeClassPtr, "state");
			DebuggerBrowsableAttribute.NativeMethodInfoPtr__ctor_Public_Void_DebuggerBrowsableState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerBrowsableAttribute>.NativeClassPtr, 100674309);
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerBrowsableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x060052D2 RID: 21202 RVA: 0x001BF298 File Offset: 0x001BD498
		// (set) Token: 0x060052D3 RID: 21203 RVA: 0x001BF2C0 File Offset: 0x001BD4C0
		public unsafe DebuggerBrowsableState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerBrowsableAttribute.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerBrowsableAttribute.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x0400460F RID: 17935
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04004610 RID: 17936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebuggerBrowsableState_0;
	}
}
