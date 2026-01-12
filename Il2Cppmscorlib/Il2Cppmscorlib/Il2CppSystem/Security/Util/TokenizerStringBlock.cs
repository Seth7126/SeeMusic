using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Util
{
	// Token: 0x02000387 RID: 903
	public sealed class TokenizerStringBlock : Object
	{
		// Token: 0x06002BC7 RID: 11207 RVA: 0x000FA8BC File Offset: 0x000F8ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311082, XrefRangeEnd = 1311087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TokenizerStringBlock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerStringBlock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000FA908 File Offset: 0x000F8B08
		// Note: this type is marked as 'beforefieldinit'.
		static TokenizerStringBlock()
		{
			Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Util", "TokenizerStringBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr);
			TokenizerStringBlock.NativeFieldInfoPtr_m_block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr, "m_block");
			TokenizerStringBlock.NativeFieldInfoPtr_m_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr, "m_next");
			TokenizerStringBlock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerStringBlock>.NativeClassPtr, 100669604);
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x0000215C File Offset: 0x0000035C
		public TokenizerStringBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002BCA RID: 11210 RVA: 0x000FA974 File Offset: 0x000F8B74
		// (set) Token: 0x06002BCB RID: 11211 RVA: 0x000FA9A8 File Offset: 0x000F8BA8
		public unsafe Il2CppStringArray m_block
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStringBlock.NativeFieldInfoPtr_m_block);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStringBlock.NativeFieldInfoPtr_m_block), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x000FA9D0 File Offset: 0x000F8BD0
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x000FAA04 File Offset: 0x000F8C04
		public unsafe TokenizerStringBlock m_next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStringBlock.NativeFieldInfoPtr_m_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerStringBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerStringBlock.NativeFieldInfoPtr_m_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040026FE RID: 9982
		private static readonly IntPtr NativeFieldInfoPtr_m_block;

		// Token: 0x040026FF RID: 9983
		private static readonly IntPtr NativeFieldInfoPtr_m_next;

		// Token: 0x04002700 RID: 9984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
