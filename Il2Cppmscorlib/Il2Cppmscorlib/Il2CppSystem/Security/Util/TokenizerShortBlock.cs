using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Util
{
	// Token: 0x02000386 RID: 902
	public sealed class TokenizerShortBlock : Object
	{
		// Token: 0x06002BC0 RID: 11200 RVA: 0x000FA74C File Offset: 0x000F894C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1311077, XrefRangeEnd = 1311082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TokenizerShortBlock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenizerShortBlock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x000FA798 File Offset: 0x000F8998
		// Note: this type is marked as 'beforefieldinit'.
		static TokenizerShortBlock()
		{
			Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Util", "TokenizerShortBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr);
			TokenizerShortBlock.NativeFieldInfoPtr_m_block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr, "m_block");
			TokenizerShortBlock.NativeFieldInfoPtr_m_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr, "m_next");
			TokenizerShortBlock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenizerShortBlock>.NativeClassPtr, 100669603);
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x0000215C File Offset: 0x0000035C
		public TokenizerShortBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000FA804 File Offset: 0x000F8A04
		// (set) Token: 0x06002BC4 RID: 11204 RVA: 0x000FA838 File Offset: 0x000F8A38
		public unsafe Il2CppStructArray<short> m_block
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerShortBlock.NativeFieldInfoPtr_m_block);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerShortBlock.NativeFieldInfoPtr_m_block), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000FA860 File Offset: 0x000F8A60
		// (set) Token: 0x06002BC6 RID: 11206 RVA: 0x000FA894 File Offset: 0x000F8A94
		public unsafe TokenizerShortBlock m_next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerShortBlock.NativeFieldInfoPtr_m_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TokenizerShortBlock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TokenizerShortBlock.NativeFieldInfoPtr_m_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040026FB RID: 9979
		private static readonly IntPtr NativeFieldInfoPtr_m_block;

		// Token: 0x040026FC RID: 9980
		private static readonly IntPtr NativeFieldInfoPtr_m_next;

		// Token: 0x040026FD RID: 9981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
