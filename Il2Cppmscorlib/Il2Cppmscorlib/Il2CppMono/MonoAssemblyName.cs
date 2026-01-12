using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x0200003F RID: 63
	[StructLayout(2)]
	public struct MonoAssemblyName
	{
		// Token: 0x060000EC RID: 236 RVA: 0x000078C8 File Offset: 0x00005AC8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoAssemblyName()
		{
			Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "MonoAssemblyName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr);
			MonoAssemblyName.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "name");
			MonoAssemblyName.NativeFieldInfoPtr_culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "culture");
			MonoAssemblyName.NativeFieldInfoPtr_hash_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "hash_value");
			MonoAssemblyName.NativeFieldInfoPtr_public_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "public_key");
			MonoAssemblyName.NativeFieldInfoPtr_public_key_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "public_key_token");
			MonoAssemblyName.NativeFieldInfoPtr_hash_alg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "hash_alg");
			MonoAssemblyName.NativeFieldInfoPtr_hash_len = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "hash_len");
			MonoAssemblyName.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "flags");
			MonoAssemblyName.NativeFieldInfoPtr_major = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "major");
			MonoAssemblyName.NativeFieldInfoPtr_minor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "minor");
			MonoAssemblyName.NativeFieldInfoPtr_build = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "build");
			MonoAssemblyName.NativeFieldInfoPtr_revision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "revision");
			MonoAssemblyName.NativeFieldInfoPtr_arch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "arch");
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000079FC File Offset: 0x00005BFC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, ref this));
		}

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr_culture;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeFieldInfoPtr_hash_value;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeFieldInfoPtr_public_key;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeFieldInfoPtr_public_key_token;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeFieldInfoPtr_hash_alg;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeFieldInfoPtr_hash_len;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeFieldInfoPtr_major;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr_minor;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeFieldInfoPtr_build;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeFieldInfoPtr_revision;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeFieldInfoPtr_arch;

		// Token: 0x04000213 RID: 531
		[FieldOffset(0)]
		public IntPtr name;

		// Token: 0x04000214 RID: 532
		[FieldOffset(8)]
		public IntPtr culture;

		// Token: 0x04000215 RID: 533
		[FieldOffset(16)]
		public IntPtr hash_value;

		// Token: 0x04000216 RID: 534
		[FieldOffset(24)]
		public IntPtr public_key;

		// Token: 0x04000217 RID: 535
		[FieldOffset(32)]
		public MonoAssemblyName._public_key_token_e__FixedBuffer public_key_token;

		// Token: 0x04000218 RID: 536
		[FieldOffset(52)]
		public uint hash_alg;

		// Token: 0x04000219 RID: 537
		[FieldOffset(56)]
		public uint hash_len;

		// Token: 0x0400021A RID: 538
		[FieldOffset(60)]
		public uint flags;

		// Token: 0x0400021B RID: 539
		[FieldOffset(64)]
		public ushort major;

		// Token: 0x0400021C RID: 540
		[FieldOffset(66)]
		public ushort minor;

		// Token: 0x0400021D RID: 541
		[FieldOffset(68)]
		public ushort build;

		// Token: 0x0400021E RID: 542
		[FieldOffset(70)]
		public ushort revision;

		// Token: 0x0400021F RID: 543
		[FieldOffset(72)]
		public ushort arch;

		// Token: 0x02000040 RID: 64
		[ObfuscatedName("Mono.MonoAssemblyName/<public_key_token>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _public_key_token_e__FixedBuffer
		{
			// Token: 0x060000EE RID: 238 RVA: 0x00007A0E File Offset: 0x00005C0E
			// Note: this type is marked as 'beforefieldinit'.
			static _public_key_token_e__FixedBuffer()
			{
				Il2CppClassPointerStore<MonoAssemblyName._public_key_token_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoAssemblyName>.NativeClassPtr, "<public_key_token>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoAssemblyName._public_key_token_e__FixedBuffer>.NativeClassPtr);
				MonoAssemblyName._public_key_token_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoAssemblyName._public_key_token_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00007A42 File Offset: 0x00005C42
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MonoAssemblyName._public_key_token_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04000221 RID: 545
			[FieldOffset(0)]
			public byte FixedElementField;
		}
	}
}
