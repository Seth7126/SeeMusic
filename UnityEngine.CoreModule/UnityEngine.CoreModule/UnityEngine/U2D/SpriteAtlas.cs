using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.U2D
{
	// Token: 0x02000693 RID: 1683
	public class SpriteAtlas : Object
	{
		// Token: 0x06002322 RID: 8994 RVA: 0x00070D70 File Offset: 0x0006EF70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836581, RefRangeEnd = 836582, XrefRangeStart = 836579, XrefRangeEnd = 836581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanBindTo(Sprite sprite)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteAtlas.NativeMethodInfoPtr_CanBindTo_Public_Boolean_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x00070DD8 File Offset: 0x0006EFD8
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteAtlas()
		{
			Il2CppClassPointerStore<SpriteAtlas>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "SpriteAtlas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteAtlas>.NativeClassPtr);
			SpriteAtlas.NativeMethodInfoPtr_CanBindTo_Public_Boolean_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteAtlas>.NativeClassPtr, 100665950);
			SpriteAtlas.get_isVariantDelegateField = IL2CPP.ResolveICall<SpriteAtlas.get_isVariantDelegate>("UnityEngine.U2D.SpriteAtlas::get_isVariant");
			SpriteAtlas.get_tagDelegateField = IL2CPP.ResolveICall<SpriteAtlas.get_tagDelegate>("UnityEngine.U2D.SpriteAtlas::get_tag");
			SpriteAtlas.get_spriteCountDelegateField = IL2CPP.ResolveICall<SpriteAtlas.get_spriteCountDelegate>("UnityEngine.U2D.SpriteAtlas::get_spriteCount");
			SpriteAtlas.GetSpriteDelegateField = IL2CPP.ResolveICall<SpriteAtlas.GetSpriteDelegate>("UnityEngine.U2D.SpriteAtlas::GetSprite");
			SpriteAtlas.GetSpritesScriptingDelegateField = IL2CPP.ResolveICall<SpriteAtlas.GetSpritesScriptingDelegate>("UnityEngine.U2D.SpriteAtlas::GetSpritesScripting");
			SpriteAtlas.GetSpritesWithNameScriptingDelegateField = IL2CPP.ResolveICall<SpriteAtlas.GetSpritesWithNameScriptingDelegate>("UnityEngine.U2D.SpriteAtlas::GetSpritesWithNameScripting");
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public SpriteAtlas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06002325 RID: 8997 RVA: 0x00070E76 File Offset: 0x0006F076
		public bool isVariant
		{
			get
			{
				return SpriteAtlas.get_isVariantDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x00070E88 File Offset: 0x0006F088
		public string tag
		{
			get
			{
				IntPtr intPtr = SpriteAtlas.get_tagDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06002327 RID: 8999 RVA: 0x00070EB2 File Offset: 0x0006F0B2
		public int spriteCount
		{
			get
			{
				return SpriteAtlas.get_spriteCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x00070EC4 File Offset: 0x0006F0C4
		public Sprite GetSprite(string name)
		{
			IntPtr intPtr = SpriteAtlas.GetSpriteDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x00070F04 File Offset: 0x0006F104
		public int GetSprites(Il2CppReferenceArray<Sprite> sprites)
		{
			return this.GetSpritesScripting(sprites);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x00070F20 File Offset: 0x0006F120
		public int GetSprites(Il2CppReferenceArray<Sprite> sprites, string name)
		{
			return this.GetSpritesWithNameScripting(sprites, name);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00070F3A File Offset: 0x0006F13A
		public int GetSpritesScripting(Il2CppReferenceArray<Sprite> sprites)
		{
			return SpriteAtlas.GetSpritesScriptingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(sprites));
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x00070F55 File Offset: 0x0006F155
		public int GetSpritesWithNameScripting(Il2CppReferenceArray<Sprite> sprites, string name)
		{
			return SpriteAtlas.GetSpritesWithNameScriptingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(sprites), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x040015C5 RID: 5573
		private static readonly IntPtr NativeMethodInfoPtr_CanBindTo_Public_Boolean_Sprite_0;

		// Token: 0x040015C6 RID: 5574
		private static readonly SpriteAtlas.get_isVariantDelegate get_isVariantDelegateField;

		// Token: 0x040015C7 RID: 5575
		private static readonly SpriteAtlas.get_tagDelegate get_tagDelegateField;

		// Token: 0x040015C8 RID: 5576
		private static readonly SpriteAtlas.get_spriteCountDelegate get_spriteCountDelegateField;

		// Token: 0x040015C9 RID: 5577
		private static readonly SpriteAtlas.GetSpriteDelegate GetSpriteDelegateField;

		// Token: 0x040015CA RID: 5578
		private static readonly SpriteAtlas.GetSpritesScriptingDelegate GetSpritesScriptingDelegateField;

		// Token: 0x040015CB RID: 5579
		private static readonly SpriteAtlas.GetSpritesWithNameScriptingDelegate GetSpritesWithNameScriptingDelegateField;

		// Token: 0x02000694 RID: 1684
		// (Invoke) Token: 0x0600232E RID: 9006
		private delegate bool get_isVariantDelegate(IntPtr @this);

		// Token: 0x02000695 RID: 1685
		// (Invoke) Token: 0x06002330 RID: 9008
		private delegate IntPtr get_tagDelegate(IntPtr @this);

		// Token: 0x02000696 RID: 1686
		// (Invoke) Token: 0x06002332 RID: 9010
		private delegate int get_spriteCountDelegate(IntPtr @this);

		// Token: 0x02000697 RID: 1687
		// (Invoke) Token: 0x06002334 RID: 9012
		private delegate IntPtr GetSpriteDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000698 RID: 1688
		// (Invoke) Token: 0x06002336 RID: 9014
		private delegate int GetSpritesScriptingDelegate(IntPtr @this, IntPtr sprites);

		// Token: 0x02000699 RID: 1689
		// (Invoke) Token: 0x06002338 RID: 9016
		private delegate int GetSpritesWithNameScriptingDelegate(IntPtr @this, IntPtr sprites, IntPtr name);
	}
}
