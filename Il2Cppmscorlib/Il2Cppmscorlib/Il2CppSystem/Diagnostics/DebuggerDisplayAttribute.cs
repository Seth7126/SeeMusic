using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A8 RID: 1704
	public sealed class DebuggerDisplayAttribute : Attribute
	{
		// Token: 0x060052D9 RID: 21209 RVA: 0x001BF3F0 File Offset: 0x001BD5F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355849, XrefRangeEnd = 1355861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerDisplayAttribute(string value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerDisplayAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (set) Token: 0x060052DA RID: 21210 RVA: 0x001BF454 File Offset: 0x001BD654
		public unsafe string Name
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerDisplayAttribute.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014C3 RID: 5315
		// (set) Token: 0x060052DB RID: 21211 RVA: 0x001BF4B0 File Offset: 0x001BD6B0
		public unsafe string Type
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerDisplayAttribute.NativeMethodInfoPtr_set_Type_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x001BF50C File Offset: 0x001BD70C
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerDisplayAttribute()
		{
			Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerDisplayAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr);
			DebuggerDisplayAttribute.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, "name");
			DebuggerDisplayAttribute.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, "value");
			DebuggerDisplayAttribute.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, "type");
			DebuggerDisplayAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, 100674311);
			DebuggerDisplayAttribute.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, 100674312);
			DebuggerDisplayAttribute.NativeMethodInfoPtr_set_Type_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerDisplayAttribute>.NativeClassPtr, 100674313);
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerDisplayAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x001BF5B4 File Offset: 0x001BD7B4
		// (set) Token: 0x060052DF RID: 21215 RVA: 0x001BF5DD File Offset: 0x001BD7DD
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x060052E0 RID: 21216 RVA: 0x001BF604 File Offset: 0x001BD804
		// (set) Token: 0x060052E1 RID: 21217 RVA: 0x001BF62D File Offset: 0x001BD82D
		public unsafe string value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x060052E2 RID: 21218 RVA: 0x001BF654 File Offset: 0x001BD854
		// (set) Token: 0x060052E3 RID: 21219 RVA: 0x001BF67D File Offset: 0x001BD87D
		public unsafe string type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebuggerDisplayAttribute.NativeFieldInfoPtr_type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004613 RID: 17939
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04004614 RID: 17940
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04004615 RID: 17941
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04004616 RID: 17942
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004617 RID: 17943
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04004618 RID: 17944
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_String_0;
	}
}
