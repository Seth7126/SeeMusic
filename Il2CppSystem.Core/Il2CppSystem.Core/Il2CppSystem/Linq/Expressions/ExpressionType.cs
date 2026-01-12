using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000E9 RID: 233
	[OriginalName("System.Core.dll", "System.Linq.Expressions", "ExpressionType")]
	public enum ExpressionType
	{
		// Token: 0x040005FC RID: 1532
		Add,
		// Token: 0x040005FD RID: 1533
		AddChecked,
		// Token: 0x040005FE RID: 1534
		And,
		// Token: 0x040005FF RID: 1535
		AndAlso,
		// Token: 0x04000600 RID: 1536
		ArrayLength,
		// Token: 0x04000601 RID: 1537
		ArrayIndex,
		// Token: 0x04000602 RID: 1538
		Call,
		// Token: 0x04000603 RID: 1539
		Coalesce,
		// Token: 0x04000604 RID: 1540
		Conditional,
		// Token: 0x04000605 RID: 1541
		Constant,
		// Token: 0x04000606 RID: 1542
		Convert,
		// Token: 0x04000607 RID: 1543
		ConvertChecked,
		// Token: 0x04000608 RID: 1544
		Divide,
		// Token: 0x04000609 RID: 1545
		Equal,
		// Token: 0x0400060A RID: 1546
		ExclusiveOr,
		// Token: 0x0400060B RID: 1547
		GreaterThan,
		// Token: 0x0400060C RID: 1548
		GreaterThanOrEqual,
		// Token: 0x0400060D RID: 1549
		Invoke,
		// Token: 0x0400060E RID: 1550
		Lambda,
		// Token: 0x0400060F RID: 1551
		LeftShift,
		// Token: 0x04000610 RID: 1552
		LessThan,
		// Token: 0x04000611 RID: 1553
		LessThanOrEqual,
		// Token: 0x04000612 RID: 1554
		ListInit,
		// Token: 0x04000613 RID: 1555
		MemberAccess,
		// Token: 0x04000614 RID: 1556
		MemberInit,
		// Token: 0x04000615 RID: 1557
		Modulo,
		// Token: 0x04000616 RID: 1558
		Multiply,
		// Token: 0x04000617 RID: 1559
		MultiplyChecked,
		// Token: 0x04000618 RID: 1560
		Negate,
		// Token: 0x04000619 RID: 1561
		UnaryPlus,
		// Token: 0x0400061A RID: 1562
		NegateChecked,
		// Token: 0x0400061B RID: 1563
		New,
		// Token: 0x0400061C RID: 1564
		NewArrayInit,
		// Token: 0x0400061D RID: 1565
		NewArrayBounds,
		// Token: 0x0400061E RID: 1566
		Not,
		// Token: 0x0400061F RID: 1567
		NotEqual,
		// Token: 0x04000620 RID: 1568
		Or,
		// Token: 0x04000621 RID: 1569
		OrElse,
		// Token: 0x04000622 RID: 1570
		Parameter,
		// Token: 0x04000623 RID: 1571
		Power,
		// Token: 0x04000624 RID: 1572
		Quote,
		// Token: 0x04000625 RID: 1573
		RightShift,
		// Token: 0x04000626 RID: 1574
		Subtract,
		// Token: 0x04000627 RID: 1575
		SubtractChecked,
		// Token: 0x04000628 RID: 1576
		TypeAs,
		// Token: 0x04000629 RID: 1577
		TypeIs,
		// Token: 0x0400062A RID: 1578
		Assign,
		// Token: 0x0400062B RID: 1579
		Block,
		// Token: 0x0400062C RID: 1580
		DebugInfo,
		// Token: 0x0400062D RID: 1581
		Decrement,
		// Token: 0x0400062E RID: 1582
		Dynamic,
		// Token: 0x0400062F RID: 1583
		Default,
		// Token: 0x04000630 RID: 1584
		Extension,
		// Token: 0x04000631 RID: 1585
		Goto,
		// Token: 0x04000632 RID: 1586
		Increment,
		// Token: 0x04000633 RID: 1587
		Index,
		// Token: 0x04000634 RID: 1588
		Label,
		// Token: 0x04000635 RID: 1589
		RuntimeVariables,
		// Token: 0x04000636 RID: 1590
		Loop,
		// Token: 0x04000637 RID: 1591
		Switch,
		// Token: 0x04000638 RID: 1592
		Throw,
		// Token: 0x04000639 RID: 1593
		Try,
		// Token: 0x0400063A RID: 1594
		Unbox,
		// Token: 0x0400063B RID: 1595
		AddAssign,
		// Token: 0x0400063C RID: 1596
		AndAssign,
		// Token: 0x0400063D RID: 1597
		DivideAssign,
		// Token: 0x0400063E RID: 1598
		ExclusiveOrAssign,
		// Token: 0x0400063F RID: 1599
		LeftShiftAssign,
		// Token: 0x04000640 RID: 1600
		ModuloAssign,
		// Token: 0x04000641 RID: 1601
		MultiplyAssign,
		// Token: 0x04000642 RID: 1602
		OrAssign,
		// Token: 0x04000643 RID: 1603
		PowerAssign,
		// Token: 0x04000644 RID: 1604
		RightShiftAssign,
		// Token: 0x04000645 RID: 1605
		SubtractAssign,
		// Token: 0x04000646 RID: 1606
		AddAssignChecked,
		// Token: 0x04000647 RID: 1607
		MultiplyAssignChecked,
		// Token: 0x04000648 RID: 1608
		SubtractAssignChecked,
		// Token: 0x04000649 RID: 1609
		PreIncrementAssign,
		// Token: 0x0400064A RID: 1610
		PreDecrementAssign,
		// Token: 0x0400064B RID: 1611
		PostIncrementAssign,
		// Token: 0x0400064C RID: 1612
		PostDecrementAssign,
		// Token: 0x0400064D RID: 1613
		TypeEqual,
		// Token: 0x0400064E RID: 1614
		OnesComplement,
		// Token: 0x0400064F RID: 1615
		IsTrue,
		// Token: 0x04000650 RID: 1616
		IsFalse
	}
}
