using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A7 RID: 1703
	public sealed class DebuggerTypeProxyAttribute : Attribute
	{
		// Token: 0x060052D4 RID: 21204 RVA: 0x001BF2E4 File Offset: 0x001BD4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355835, XrefRangeEnd = 1355849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerTypeProxyAttribute(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerTypeProxyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerTypeProxyAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x001BF348 File Offset: 0x001BD548
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerTypeProxyAttribute()
		{
			Il2CppClassPointerStore<DebuggerTypeProxyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerTypeProxyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerTypeProxyAttribute>.NativeClassPtr);
			DebuggerTypeProxyAttribute.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerTypeProxyAttribute>.NativeClassPtr, "typeName");
			DebuggerTypeProxyAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerTypeProxyAttribute>.NativeClassPtr, 100674310);
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerTypeProxyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x060052D7 RID: 21207 RVA: 0x001BF3A0 File Offset: 0x001BD5A0
		// (set) Token: 0x060052D8 RID: 21208 RVA: 0x001BF3C9 File Offset: 0x001BD5C9
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerTypeProxyAttribute.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerTypeProxyAttribute.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004611 RID: 17937
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x04004612 RID: 17938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
