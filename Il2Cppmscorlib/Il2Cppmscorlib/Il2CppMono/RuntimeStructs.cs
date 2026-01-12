using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x0200003A RID: 58
	public static class RuntimeStructs : Object
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x000076C0 File Offset: 0x000058C0
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeStructs()
		{
			Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeStructs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeStructs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0200003B RID: 59
		[StructLayout(2)]
		public struct RemoteClass
		{
			// Token: 0x060000E4 RID: 228 RVA: 0x000076E8 File Offset: 0x000058E8
			// Note: this type is marked as 'beforefieldinit'.
			static RemoteClass()
			{
				Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr, "RemoteClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr);
				RuntimeStructs.RemoteClass.NativeFieldInfoPtr_default_vtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, "default_vtable");
				RuntimeStructs.RemoteClass.NativeFieldInfoPtr_xdomain_vtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, "xdomain_vtable");
				RuntimeStructs.RemoteClass.NativeFieldInfoPtr_proxy_class = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, "proxy_class");
				RuntimeStructs.RemoteClass.NativeFieldInfoPtr_proxy_class_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, "proxy_class_name");
				RuntimeStructs.RemoteClass.NativeFieldInfoPtr_interface_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, "interface_count");
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00007777 File Offset: 0x00005977
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeStructs.RemoteClass>.NativeClassPtr, ref this));
			}

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeFieldInfoPtr_default_vtable;

			// Token: 0x040001EF RID: 495
			private static readonly IntPtr NativeFieldInfoPtr_xdomain_vtable;

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeFieldInfoPtr_proxy_class;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr_proxy_class_name;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr_interface_count;

			// Token: 0x040001F3 RID: 499
			[FieldOffset(0)]
			public IntPtr default_vtable;

			// Token: 0x040001F4 RID: 500
			[FieldOffset(8)]
			public IntPtr xdomain_vtable;

			// Token: 0x040001F5 RID: 501
			[FieldOffset(16)]
			public IntPtr proxy_class;

			// Token: 0x040001F6 RID: 502
			[FieldOffset(24)]
			public IntPtr proxy_class_name;

			// Token: 0x040001F7 RID: 503
			[FieldOffset(32)]
			public uint interface_count;
		}

		// Token: 0x0200003C RID: 60
		[StructLayout(2)]
		public struct MonoClass
		{
			// Token: 0x060000E6 RID: 230 RVA: 0x00007789 File Offset: 0x00005989
			// Note: this type is marked as 'beforefieldinit'.
			static MonoClass()
			{
				Il2CppClassPointerStore<RuntimeStructs.MonoClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr, "MonoClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeStructs.MonoClass>.NativeClassPtr);
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x000077A9 File Offset: 0x000059A9
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeStructs.MonoClass>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200003D RID: 61
		[StructLayout(2)]
		public struct GenericParamInfo
		{
			// Token: 0x060000E8 RID: 232 RVA: 0x000077BC File Offset: 0x000059BC
			// Note: this type is marked as 'beforefieldinit'.
			static GenericParamInfo()
			{
				Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr, "GenericParamInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr);
				RuntimeStructs.GenericParamInfo.NativeFieldInfoPtr_pklass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, "pklass");
				RuntimeStructs.GenericParamInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, "name");
				RuntimeStructs.GenericParamInfo.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, "flags");
				RuntimeStructs.GenericParamInfo.NativeFieldInfoPtr_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, "token");
				RuntimeStructs.GenericParamInfo.NativeFieldInfoPtr_constraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, "constraints");
			}

			// Token: 0x060000E9 RID: 233 RVA: 0x0000784B File Offset: 0x00005A4B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeStructs.GenericParamInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeFieldInfoPtr_pklass;

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeFieldInfoPtr_flags;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeFieldInfoPtr_token;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeFieldInfoPtr_constraints;

			// Token: 0x040001FD RID: 509
			[FieldOffset(0)]
			public IntPtr pklass;

			// Token: 0x040001FE RID: 510
			[FieldOffset(8)]
			public IntPtr name;

			// Token: 0x040001FF RID: 511
			[FieldOffset(16)]
			public ushort flags;

			// Token: 0x04000200 RID: 512
			[FieldOffset(20)]
			public uint token;

			// Token: 0x04000201 RID: 513
			[FieldOffset(24)]
			public IntPtr constraints;
		}

		// Token: 0x0200003E RID: 62
		[StructLayout(2)]
		public struct GPtrArray
		{
			// Token: 0x060000EA RID: 234 RVA: 0x00007860 File Offset: 0x00005A60
			// Note: this type is marked as 'beforefieldinit'.
			static GPtrArray()
			{
				Il2CppClassPointerStore<RuntimeStructs.GPtrArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeStructs>.NativeClassPtr, "GPtrArray");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeStructs.GPtrArray>.NativeClassPtr);
				RuntimeStructs.GPtrArray.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GPtrArray>.NativeClassPtr, "data");
				RuntimeStructs.GPtrArray.NativeFieldInfoPtr_len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeStructs.GPtrArray>.NativeClassPtr, "len");
			}

			// Token: 0x060000EB RID: 235 RVA: 0x000078B3 File Offset: 0x00005AB3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeStructs.GPtrArray>.NativeClassPtr, ref this));
			}

			// Token: 0x04000202 RID: 514
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x04000203 RID: 515
			private static readonly IntPtr NativeFieldInfoPtr_len;

			// Token: 0x04000204 RID: 516
			[FieldOffset(0)]
			public IntPtr data;

			// Token: 0x04000205 RID: 517
			[FieldOffset(8)]
			public int len;
		}
	}
}
