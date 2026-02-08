using Godot;
using System;

public partial class Computer : Node2D
{
	[Export]
	public Button PhotoshopButton, OrderButton, BrowserButton, BrowserTabFakeIdBut, BrowserIdFormatBut;
	[Export]
	public Node2D PhotoShopPanel, BrowserPanel, OrdersPanel;

	[Export]
	public Panel BrowserSecondTabPanel;

	public override void _Ready()
	{
		BrowserButton.Pressed += OnBrowserButtonPressed;
		BrowserTabFakeIdBut.Pressed += OnBrowserTabFakeIdButPressed;
		BrowserIdFormatBut.Pressed += OnBrowserIdFormatButPressed;
		OrderButton.Pressed += () => SetShowPanel(2);
		PhotoshopButton.Pressed += () => SetShowPanel(0);

		var arr = new Node2D[] { PhotoShopPanel, BrowserPanel, OrdersPanel };
		foreach (var node in arr)
		{
			node.Visible = false;
		}
	}

	private void SetShowPanel(int index)
	{
		var arr = new Node2D[] { PhotoShopPanel, BrowserPanel, OrdersPanel };
		for (int i = 0; i < 3; i += 1)
		{
			if (i == index)
			{
				arr[i].Visible = !arr[i].Visible;
			}
			else
			{
				arr[i].Visible = false;
			}
		}
	}

	public void OnBrowserButtonPressed()
	{
		SetShowPanel(1);
	}

	public void OnBrowserTabFakeIdButPressed()
	{
		BrowserSecondTabPanel.Visible = false;
	}

	public void OnBrowserIdFormatButPressed()
	{
		BrowserSecondTabPanel.Visible = true;
	}

	public void _on_back_button_pressed()
	{
		Visible = false;
	}
}
